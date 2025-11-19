using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.UI;
using HealthcareManagement.Entities;
using HealthcareManagment.Authorization;
using HealthcareManagment.Common.Dto;
using HealthcareManagment.Doctors.Dto;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace HealthcareManagment.Doctors
{
    [AbpAuthorize(PermissionNames.Pages_Doctors)]
    public class DoctorAppService : ApplicationService, IDoctorAppService
    {
        private readonly IRepository<Doctor, int> _doctorRepository;
        private readonly IRepository<PatientDoctor, int> _patientDoctorRepository;

        public DoctorAppService(
            IRepository<Doctor, int> doctorRepository,
            IRepository<PatientDoctor, int> patientDoctorRepository)
        {
            _doctorRepository = doctorRepository;
            _patientDoctorRepository = patientDoctorRepository;
        }

        // GET BY ID
        public async Task<DoctorDto> GetAsync(EntityDto<int> input)
        {
            var doctor = await _doctorRepository.GetAsync(input.Id);

            return new DoctorDto
            {
                Id = doctor.Id,
                Name = doctor.DoctorName,
                Specialization = doctor.Speciality
            };
        }

        public async Task<PagedResultDto<DoctorDto>> GetAllAsync(PagedRequestDto input)
        {
            var keyword = input.Keyword?.Trim().ToLower();

            var query = _doctorRepository.GetAll();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.DoctorName.ToLower().Contains(keyword) ||
                    x.Speciality.ToLower().Contains(keyword)
                );
            }

            string sorting = input.Sorting?.Trim().ToLower() ?? "";

            sorting = sorting switch
            {
                "name asc" => "DoctorName asc",
                "name desc" => "DoctorName desc",

                "specialization asc" => "Speciality asc",
                "specialization desc" => "Speciality desc",
                "speciality asc" => "Speciality asc",      
                "speciality desc" => "Speciality desc",
                "specialization" => "Speciality asc",      
                "speciality" => "Speciality asc",

                _ => "Id asc"
            };


            query = query.OrderBy(sorting);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            var result = items.Select(x => new DoctorDto
            {
                Id = x.Id,
                Name = x.DoctorName,
                Specialization = x.Speciality
            }).ToList();

            return new PagedResultDto<DoctorDto>(totalCount, result);
        }


        // CREATE
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto input)
        {
            var doctor = new Doctor
            {
                DoctorName = input.Name,
                Speciality = input.Specialization
            };

            var id = await _doctorRepository.InsertAndGetIdAsync(doctor);

            return new DoctorDto
            {
                Id = id,
                Name = doctor.DoctorName,
                Specialization = doctor.Speciality
            };
        }

        // UPDATE
        public async Task<DoctorDto> UpdateAsync(UpdateDoctorDto input)
        {
            var doctor = await _doctorRepository.GetAsync(input.Id);

            doctor.DoctorName = input.Name;
            doctor.Speciality = input.Specialization;

            await _doctorRepository.UpdateAsync(doctor);

            return new DoctorDto
            {
                Id = doctor.Id,
                Name = doctor.DoctorName,
                Specialization = doctor.Speciality
            };
        }

        public async Task DeleteAsync(EntityDto<int> input)
        {
            int doctorId = input.Id;

            var patientsWithDoctor = await _patientDoctorRepository.GetAll()
                .Where(x => x.DoctorId == doctorId)
                .Select(x => x.PatientId)
                .Distinct()
                .ToListAsync();

            if (!patientsWithDoctor.Any())
            {
                await _doctorRepository.DeleteAsync(doctorId);
                return;
            }

            foreach (var patientId in patientsWithDoctor)
            {
                var assignedDoctors = await _patientDoctorRepository.GetAll()
                    .Where(x => x.PatientId == patientId)
                    .Select(x => x.DoctorId)
                    .ToListAsync();

                if (assignedDoctors.Count == 1 && assignedDoctors.Contains(doctorId))
                {
                    throw new UserFriendlyException(
                        $"Doctor cannot be deleted because they are the ONLY doctor assigned to patient ID {patientId}."
                    );
                }
            }

            await _doctorRepository.DeleteAsync(doctorId);
        }
    }
}
