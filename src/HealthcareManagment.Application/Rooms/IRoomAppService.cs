using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using HealthcareManagement.Rooms.Dto;
using HealthcareManagment.Common.Dto;

namespace HealthcareManagement.Rooms
{
    public interface IRoomAppService : IApplicationService
    {
        Task<RoomDto> GetAsync(EntityDto<int> input);
        //Task<PagedResultDto<RoomDto>> GetAllAsync(
        //    string keyword,
        //    string sorting,
        //    int skipCount,
        //    int maxResultCount);
        Task<PagedResultDto<RoomDto>> GetAllAsync(PagedRequestDto input);
        Task<RoomDto> CreateAsync(CreateRoomDto input);
        Task<RoomDto> UpdateAsync(UpdateRoomDto input);
        Task DeleteAsync(EntityDto<int> input);
    }
}
