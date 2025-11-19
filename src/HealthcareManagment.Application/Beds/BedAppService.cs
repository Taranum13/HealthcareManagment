using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.UI;
using HealthcareManagement.Entities;
using HealthcareManagment.Authorization;
using HealthcareManagment.Beds.Dto;
using HealthcareManagment.Common.Dto;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace HealthcareManagment.Beds
{
    [AbpAuthorize(PermissionNames.Pages_Beds)]
    public class BedAppService : ApplicationService, IBedAppService
    {
        private readonly IRepository<Bed, int> _bedRepository;
        private readonly IRepository<Room, int> _roomRepository;

        public BedAppService(
            IRepository<Bed, int> bedRepository,
            IRepository<Room, int> roomRepository)
        {
            _bedRepository = bedRepository;
            _roomRepository = roomRepository;
        }

        public async Task<BedDto> GetAsync(EntityDto<int> input)
        {
            var bed = await _bedRepository.GetAsync(input.Id);
            var room = await _roomRepository.FirstOrDefaultAsync(bed.RoomId);

            return new BedDto
            {
                Id = bed.Id,
                BedNumber = bed.BedNumber,
                RoomId = bed.RoomId,
                RoomNumber = room?.RoomNumber,
                IsOccupied = bed.IsOccupied
            };
        }

        public async Task<PagedResultDto<BedDto>> GetAllAsync(PagedRequestDto input)
        {
            var query =
                from b in _bedRepository.GetAll()
                join r in _roomRepository.GetAll() on b.RoomId equals r.Id
                select new
                {
                    b.Id,
                    b.BedNumber,
                    b.RoomId,
                    b.IsOccupied,
                    RoomNumber = r.RoomNumber
                };

            if (!string.IsNullOrWhiteSpace(input.Keyword))
            {
                string keyword = input.Keyword.ToLower();

                query = query.Where(x =>
                    x.BedNumber.ToLower().Contains(keyword) ||
                    x.RoomNumber.ToLower().Contains(keyword));
            }

            var totalCount = await query.CountAsync();

            string sorting = NormalizeSorting(input.Sorting);
            query = query.OrderBy(sorting);

            var items = await query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            var result = items.Select(x => new BedDto
            {
                Id = x.Id,
                BedNumber = x.BedNumber,
                RoomId = x.RoomId,
                RoomNumber = x.RoomNumber,
                IsOccupied = x.IsOccupied
            }).ToList();

            return new PagedResultDto<BedDto>(totalCount, result);
        }

        private string NormalizeSorting(string sorting)
        {
            if (sorting.IsNullOrWhiteSpace())
                return "Id DESC";

            sorting = sorting.ToLower();

            if (sorting.Contains("bednumber"))
                return sorting.Replace("bednumber", "BedNumber");

            if (sorting.Contains("roomnumber"))
                return sorting.Replace("roomnumber", "RoomNumber");

            if (sorting.Contains("isoccupied"))
                return sorting.Replace("isoccupied", "IsOccupied");

            return "Id DESC";
        }

        public async Task<BedDto> CreateAsync(CreateBedDto input)
        {
            var room = await _roomRepository.FirstOrDefaultAsync(input.RoomId);
            if (room == null)
                throw new UserFriendlyException("Room not found");

            var bedCount = await _bedRepository.GetAll()
                .CountAsync(b => b.RoomId == input.RoomId);

            if (bedCount >= room.Capacity)
                throw new UserFriendlyException("Room capacity reached. Cannot add more beds.");

            if (await _bedRepository.GetAll()
                .AnyAsync(b => b.RoomId == input.RoomId &&
                               b.BedNumber == input.BedNumber))
                throw new UserFriendlyException("This bed number already exists in the selected room.");

            var bed = new Bed
            {
                BedNumber = input.BedNumber,
                RoomId = input.RoomId,
                IsOccupied = input.IsOccupied
            };

            await _bedRepository.InsertAsync(bed);

            return new BedDto
            {
                Id = bed.Id,
                BedNumber = bed.BedNumber,
                RoomId = bed.RoomId,
                RoomNumber = room.RoomNumber,
                IsOccupied = bed.IsOccupied
            };
        }

        public async Task<BedDto> UpdateAsync(UpdateBedDto input)
        {
            var bed = await _bedRepository.GetAsync(input.Id);

            if (bed.IsOccupied &&
                (bed.BedNumber != input.BedNumber || bed.RoomId != input.RoomId))
                throw new UserFriendlyException("Cannot edit bed number or room when bed is occupied.");

            var room = await _roomRepository.FirstOrDefaultAsync(input.RoomId);
            if (room == null)
                throw new UserFriendlyException("Room not found");

            if (bed.RoomId != input.RoomId)
            {
                var bedCountInNewRoom = await _bedRepository.GetAll()
                    .CountAsync(b => b.RoomId == input.RoomId);

                if (bedCountInNewRoom >= room.Capacity)
                    throw new UserFriendlyException("Room capacity reached. Cannot move this bed to the selected room.");
            }

            if (await _bedRepository.GetAll()
                .AnyAsync(b => b.RoomId == input.RoomId &&
                               b.BedNumber == input.BedNumber &&
                               b.Id != input.Id))
                throw new UserFriendlyException("This bed number already exists in the selected room.");

            bed.BedNumber = input.BedNumber;
            bed.RoomId = input.RoomId;
            bed.IsOccupied = input.IsOccupied;

            await _bedRepository.UpdateAsync(bed);

            return new BedDto
            {
                Id = bed.Id,
                BedNumber = bed.BedNumber,
                RoomId = bed.RoomId,
                RoomNumber = room.RoomNumber,
                IsOccupied = bed.IsOccupied
            };
        }

        public async Task DeleteAsync(EntityDto<int> input)
        {
            var bed = await _bedRepository.GetAsync(input.Id);

            if (bed.IsOccupied)
                throw new UserFriendlyException("Cannot delete an occupied bed.");

            await _bedRepository.DeleteAsync(input.Id);
        }
    }
}
