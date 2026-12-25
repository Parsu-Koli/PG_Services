using Business_Logic_Layer.DTO_s.PgDto_s;
using Business_Logic_Layer.Interface;
using Data_Access_Layer.Models;
using Data_Access_Layer.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Logic_Layer.Implementation
{
    public class PgServices : IPgServices
    {
        private IPgRepositoy _repo;
        public PgServices(IPgRepositoy repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<PgResponceDto>> GetPgResponces()
        {
            var result = await _repo.GetAllPgsAsync();
            var pgDtos = result.Select(pg => new PgResponceDto
            {
                Id = pg.Id,
                Name = pg.Name,
                Address = pg.Address,
                City = pg.City,
                Pincode = pg.Pincode,
                OwnerId = pg.OwnerId,
                OwnerName = pg.Owner.Name,
                RentDueDay = pg.RentDueDay,
                ElectricityRatePerUnit = pg.ElectricityRatePerUnit,
                LateFeePerDay = pg.LateFeePerDay,
                ContactPhone = pg.ContactPhone,
                CreatedAt = pg.CreatedAt,
                UpdatedAt = pg.UpdatedAt
            }).ToList();
            return pgDtos;
        }

        public async Task<PgResponceDto> CreatePgAsync(PgResponceDto pgResponce)
        {
            var pg = new Pg
            {
                Name = pgResponce.Name,
                Address = pgResponce.Address,
                City = pgResponce.City,
                Pincode = pgResponce.Pincode,
                OwnerId = pgResponce.OwnerId,
                RentDueDay = pgResponce.RentDueDay,
                ElectricityRatePerUnit = pgResponce.ElectricityRatePerUnit,
                LateFeePerDay = pgResponce.LateFeePerDay,
                ContactPhone = pgResponce.ContactPhone
            };

            var createdPg = await _repo.AddPgAsync(pg);
            return new PgResponceDto
            {
                Id = createdPg.Id,
                Name = createdPg.Name,
                Address = createdPg.Address,
                City = createdPg.City,
                Pincode = createdPg.Pincode,
                OwnerId = createdPg.OwnerId,
                RentDueDay = createdPg.RentDueDay,
                ElectricityRatePerUnit = createdPg.ElectricityRatePerUnit,
                LateFeePerDay = createdPg.LateFeePerDay,
                ContactPhone = createdPg.ContactPhone,
                CreatedAt = createdPg.CreatedAt,
                UpdatedAt = createdPg.UpdatedAt
            };
        }
    }
}
