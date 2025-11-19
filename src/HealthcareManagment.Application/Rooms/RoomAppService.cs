using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.UI;
using HealthcareManagement.Entities;
using HealthcareManagement.Rooms.Dto;
using HealthcareManagment.Authorization;
using HealthcareManagment.Common.Dto;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace HealthcareManagement.Rooms
{
    [AbpAuthorize(PermissionNames.Pages_Rooms)]
    public class RoomAppService : ApplicationService, IRoomAppService
    {
        private readonly IRepository<Room, int> _roomRepository;
        private readonly IRepository<Bed, int> _bedRepository;

        public RoomAppService(
            IRepository<Room, int> roomRepository,
            IRepository<Bed, int> bedRepository)
        {
            _roomRepository = roomRepository;
            _bedRepository = bedRepository;
        }

        private string NormalizeSorting(string sorting)
        {
            if (sorting.IsNullOrWhiteSpace())
                return "RoomNumber asc";

            sorting = sorting.ToLower();

            if (sorting.Contains("roomnumber"))
                return sorting.Replace("roomnumber", "RoomNumber");

            if (sorting.Contains("capacity"))
                return sorting.Replace("capacity", "Capacity");

            if (sorting.Contains("id"))
                return sorting.Replace("id", "Id");

            return "RoomNumber asc";
        }

        public async Task<RoomDto> GetAsync(EntityDto<int> input)
        {
            var room = await _roomRepository.GetAsync(input.Id);

            return new RoomDto
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Capacity = room.Capacity
            };
        }

        public async Task<PagedResultDto<RoomDto>> GetAllAsync(PagedRequestDto input)
        {
            var query = _roomRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(input.Keyword))
            {
                var keyword = input.Keyword.ToLower();

                query = query.Where(x =>
                    x.RoomNumber.ToLower().Contains(keyword) ||
                    x.Capacity.ToString().Contains(keyword)
                );
            }

            var totalCount = await query.CountAsync();

            var sorting = NormalizeSorting(input.Sorting);
            query = query.OrderBy(sorting);

            var rooms = await query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            var result = rooms.Select(x => new RoomDto
            {
                Id = x.Id,
                RoomNumber = x.RoomNumber,
                Capacity = x.Capacity
            }).ToList();

            return new PagedResultDto<RoomDto>(totalCount, result);
        }

        public async Task<RoomDto> CreateAsync(CreateRoomDto input)
        {
            if (await _roomRepository.GetAll()
                .AnyAsync(x => x.RoomNumber == input.RoomNumber))
            {
                throw new UserFriendlyException("A room with this number already exists.");
            }

            var room = new Room
            {
                RoomNumber = input.RoomNumber,
                Capacity = input.Capacity
            };

            var id = await _roomRepository.InsertAndGetIdAsync(room);

            return new RoomDto
            {
                Id = id,
                RoomNumber = room.RoomNumber,
                Capacity = room.Capacity
            };
        }

        public async Task<RoomDto> UpdateAsync(UpdateRoomDto input)
        {
            var room = await _roomRepository.GetAsync(input.Id);

            if (await _roomRepository.GetAll()
                .AnyAsync(x => x.RoomNumber == input.RoomNumber && x.Id != input.Id))
            {
                throw new UserFriendlyException("Another room already uses this room number.");
            }

            room.RoomNumber = input.RoomNumber;
            room.Capacity = input.Capacity;

            await _roomRepository.UpdateAsync(room);

            return new RoomDto
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Capacity = room.Capacity
            };
        }

        public async Task DeleteAsync(EntityDto<int> input)
        {
            if (await _bedRepository.GetAll()
                .AnyAsync(b => b.RoomId == input.Id))
            {
                throw new UserFriendlyException("Cannot delete a room that has beds assigned.");
            }

            await _roomRepository.DeleteAsync(input.Id);
        }
    }
}
