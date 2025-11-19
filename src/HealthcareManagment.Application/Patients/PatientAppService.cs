using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.UI;
using HealthcareManagement.Entities;
using HealthcareManagment.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace HealthcareManagement.Patients
{
    [AbpAuthorize(PermissionNames.Pages_Patients)]
    public class PatientAppService : ApplicationService, IPatientAppService 
    {
        private readonly IRepository<Patient, int> _patientRepository;
        private readonly IRepository<Doctor, int> _doctorRepository;
        private readonly IRepository<Bed, int> _bedRepository;
        private readonly IRepository<Room, int> _roomRepository;
        private readonly IRepository<PatientDoctor, int> _patientDoctorRepository;

        public PatientAppService(
            IRepository<Patient, int> patientRepository,
            IRepository<Doctor, int> doctorRepository,
            IRepository<Bed, int> bedRepository,
            IRepository<Room, int> roomRepository,
            IRepository<PatientDoctor, int> patientDoctorRepository)
        {
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
            _bedRepository = bedRepository;
            _roomRepository = roomRepository;
            _patientDoctorRepository = patientDoctorRepository;
        }


        //public async Task<PagedResultDto<PatientListDto>> GetAllAsync(PagedAndSortedResultRequestDto input)
        //{
        //    var doctorMap = _patientDoctorRepository.GetAll();
        //    var doctorTable = _doctorRepository.GetAll();

        //    var query =
        //        from p in _patientRepository.GetAll()
        //        join b in _bedRepository.GetAll() on p.BedId equals b.Id
        //        join r in _roomRepository.GetAll() on b.RoomId equals r.Id
        //        select new PatientListDto
        //        {
        //            Id = p.Id,
        //            PatientName = p.PatientName,
        //            Age = p.Age,
        //            Gender = p.Gender,

        //            DoctorIds = doctorMap.Where(x => x.PatientId == p.Id)
        //                                 .Select(x => x.DoctorId).ToList(),

        //            DoctorNames = doctorMap
        //                .Where(x => x.PatientId == p.Id)
        //                .Join(doctorTable,
        //                    map => map.DoctorId,
        //                    d => d.Id,
        //                    (map, d) => d.DoctorName)
        //                .ToList(),

        //            BedId = b.Id,
        //            BedNumber = b.BedNumber,
        //            RoomId = r.Id,
        //            RoomNumber = r.RoomNumber,

        //            IsDischarged = p.IsDischarged
        //        };

        //    var totalCount = await query.CountAsync();

        //    var result = await query
        //        .OrderBy(input.Sorting ?? "Id asc")
        //        .Skip(input.SkipCount)
        //        .Take(input.MaxResultCount)
        //        .ToListAsync();

        //    return new PagedResultDto<PatientListDto>(totalCount, result);
        //}
        public async Task<PagedResultDto<PatientListDto>> GetAllAsync(string keyword,string sorting,int skipCount,int maxResultCount)
        {
            var doctorMap = _patientDoctorRepository.GetAll();
            var doctorTable = _doctorRepository.GetAll();

            var query =
                from p in _patientRepository.GetAll()
                join b in _bedRepository.GetAll() on p.BedId equals b.Id
                join r in _roomRepository.GetAll() on b.RoomId equals r.Id
                select new
                {
                    p,
                    b,
                    r
                };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.ToLower();

                query = query.Where(x =>
                    x.p.PatientName.ToLower().Contains(keyword) ||
                    x.p.Gender.ToLower().Contains(keyword) ||
                    x.b.BedNumber.ToLower().Contains(keyword) ||
                    x.r.RoomNumber.ToLower().Contains(keyword)
                );
            }

            var totalCount = await query.CountAsync();

            sorting = sorting?.Trim()?.ToLower() ?? "";

            string mappedSorting = sorting switch
            {
                "name asc" => "p.PatientName asc",
                "name desc" => "p.PatientName desc",
               

                "age asc" => "p.Age asc",
                "age desc" => "p.Age desc",

                

                "gender asc" => "p.Gender asc",
                "gender desc" => "p.Gender desc",

                "bednumber asc" => "b.BedNumber asc",
                "bednumber desc" => "b.BedNumber desc",

                "roomnumber asc" => "r.RoomNumber asc",
                "roomnumber desc" => "r.RoomNumber desc",

                _ => "p.Id desc"
            };

            query = query.OrderBy(mappedSorting);

            var paged = await query
                .Skip(skipCount)
                .Take(maxResultCount)
                .ToListAsync();

            var items = paged.Select(x => new PatientListDto
            {
                Id = x.p.Id,
                PatientName = x.p.PatientName,
                Age = x.p.Age,
                Gender = x.p.Gender,

                DoctorIds = doctorMap
                    .Where(m => m.PatientId == x.p.Id)
                    .Select(m => m.DoctorId)
                    .ToList(),

                DoctorNames = doctorMap
                    .Where(m => m.PatientId == x.p.Id)
                    .Join(doctorTable,
                        m => m.DoctorId,
                        d => d.Id,
                        (m, d) => d.DoctorName)
                    .ToList(),

                BedId = x.b.Id,
                BedNumber = x.b.BedNumber,
                RoomId = x.r.Id,
                RoomNumber = x.r.RoomNumber,

                IsDischarged = x.p.IsDischarged
            }).ToList();

            return new PagedResultDto<PatientListDto>(totalCount, items);
        }



        public async Task<PatientListDto> GetAsync(EntityDto<int> input)
        {
            var p = await _patientRepository.GetAsync(input.Id);

            var bed = await _bedRepository.GetAsync(p.BedId);
            var room = await _roomRepository.GetAsync(bed.RoomId);

            var doctorIds = await _patientDoctorRepository.GetAll()
                                .Where(x => x.PatientId == p.Id)
                                .Select(x => x.DoctorId)
                                .ToListAsync();

            var doctorNames = await _doctorRepository.GetAll()
                                 .Where(d => doctorIds.Contains(d.Id))
                                 .Select(d => d.DoctorName)
                                 .ToListAsync();

            return new PatientListDto
            {
                Id = p.Id,
                PatientName = p.PatientName,
                Age = p.Age,
                Gender = p.Gender,
                DoctorIds = doctorIds,
                DoctorNames = doctorNames,
                BedId = bed.Id,
                BedNumber = bed.BedNumber,
                RoomId = room.Id,
                RoomNumber = room.RoomNumber,
                IsDischarged = p.IsDischarged
            };
        }


        public async Task<PatientListDto> CreateAsync(CreatePatientDto input)
        {
            if (input.DoctorIds == null || !input.DoctorIds.Any())
                throw new UserFriendlyException("A patient must be assigned at least one doctor.");

            var bed = await _bedRepository.GetAsync(input.BedId);

            if (bed.IsOccupied)
                throw new UserFriendlyException("Bed is already occupied.");

            var patient = new Patient
            {
                PatientName = input.PatientName,
                Age = input.Age,
                Gender = input.Gender,
                BedId = input.BedId,
                IsDischarged = false
            };

            await _patientRepository.InsertAsync(patient);
            await CurrentUnitOfWork.SaveChangesAsync();

            foreach (var doctorId in input.DoctorIds)
            {
                await _patientDoctorRepository.InsertAsync(new PatientDoctor
                {
                    PatientId = patient.Id,
                    DoctorId = doctorId
                });
            }

            bed.IsOccupied = true;
            await _bedRepository.UpdateAsync(bed);

            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetAsync(new EntityDto<int>(patient.Id));
        }


        public async Task<PatientListDto> UpdateAsync(UpdatePatientDto input)
        {
            if (input.DoctorIds == null || !input.DoctorIds.Any())
                throw new UserFriendlyException("A patient must be assigned at least one doctor.");

            var patient = await _patientRepository.GetAsync(input.Id);


            if (patient.BedId != input.BedId)
            {
                var oldBed = await _bedRepository.GetAsync(patient.BedId);
                oldBed.IsOccupied = false;
                await _bedRepository.UpdateAsync(oldBed);

                var newBed = await _bedRepository.GetAsync(input.BedId);
                if (newBed.IsOccupied)
                    throw new UserFriendlyException("Selected bed is already occupied.");

                newBed.IsOccupied = true;
                await _bedRepository.UpdateAsync(newBed);
            }


            patient.PatientName = input.PatientName;
            patient.Age = input.Age;
            patient.Gender = input.Gender;
            patient.BedId = input.BedId;
            patient.IsDischarged = input.IsDischarged;

            await _patientRepository.UpdateAsync(patient);


            var existingDoctorIds = await _patientDoctorRepository.GetAll()
                .Where(x => x.PatientId == patient.Id)
                .Select(x => x.DoctorId)
                .ToListAsync();

            var newDoctorIds = input.DoctorIds.OrderBy(x => x).ToList();
            var oldDoctorIds = existingDoctorIds.OrderBy(x => x).ToList();

            bool doctorSelectionChanged = !newDoctorIds.SequenceEqual(oldDoctorIds);

            if (doctorSelectionChanged)
            {
                var oldMappings = await _patientDoctorRepository.GetAll()
                    .Where(x => x.PatientId == patient.Id)
                    .ToListAsync();

                foreach (var m in oldMappings)
                    await _patientDoctorRepository.DeleteAsync(m.Id);

                foreach (var doctorId in input.DoctorIds)
                {
                    await _patientDoctorRepository.InsertAsync(new PatientDoctor
                    {
                        PatientId = patient.Id,
                        DoctorId = doctorId
                    });
                }
            }

            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetAsync(new EntityDto<int>(patient.Id));
        }


        public async Task DeleteAsync(EntityDto<int> input)
        {
            var patient = await _patientRepository.GetAsync(input.Id);

            if (!patient.IsDischarged)
                throw new UserFriendlyException("Cannot delete a patient who is not discharged.");

            var bed = await _bedRepository.GetAsync(patient.BedId);
            bed.IsOccupied = false;
            await _bedRepository.UpdateAsync(bed);

            var mappings = await _patientDoctorRepository.GetAll()
                                .Where(x => x.PatientId == patient.Id)
                                .ToListAsync();

            foreach (var m in mappings)
                await _patientDoctorRepository.DeleteAsync(m.Id);

            await _patientRepository.DeleteAsync(input.Id);
        }
    }
}
