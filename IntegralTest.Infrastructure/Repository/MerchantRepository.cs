using IntegralTest.Domain.Entities;
using IntegralTest.Infrastructure.Context;
using IntegralTest.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;
using System.Text;

namespace IntegralTest.Infrastructure.Repository
{
    public class MerchantRepository : IMerchant
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        public MerchantRepository(AppDbContext ctx, IMemoryCache cache)
        {
            _context = ctx ?? throw new ArgumentNullException(nameof(ctx));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<Merchant> CreateMerchant(User user, Merchant merchant)
        {
            var userC = user?.Role ?? "Administrador";

            var merchanted = new Merchant
            {
                Name = merchant.Name,
                Municipality = merchant.Municipality,
                Phone = merchant.Phone,
                Email = merchant.Email,
                RecordDate = DateTime.UtcNow,
                State = "Activo",
                UpdateDate = DateTime.UtcNow,
                UpdateUser = userC
            };

            _context.Merchants.Add(merchanted);
            await _context.SaveChangesAsync();
            return merchanted;

        }

        public async Task<Merchant> DeleteMerchant(int merchantId)
        {
            var merchant = await _context.Merchants.FindAsync(merchantId) ?? 
                throw new KeyNotFoundException($"Merchant with id {merchantId} not found.");

            _context.Merchants.Remove(merchant);
            await _context.SaveChangesAsync();

            return merchant;

        }

        public async Task<Merchant> GetMerchantById(int merchantId)
        {
            var merchant = await _context.Merchants.FindAsync(merchantId);
            if (merchant == null)
            {
                throw new KeyNotFoundException($"Merchant with id {merchantId} not found.");
            }
            return merchant;
        }

        public async Task<IEnumerable<Merchant>> GetMerchants()
        {
            return await _context.Merchants.ToListAsync();
        }

        public async Task<object> GetMerchantsReport()
        {
            var reportMerchants = await _context.Merchants
                .Where(x => x.State == "Activo")
                .Select(x => new
                {
                    x.Name,
                    x.Municipality,
                    x.Phone,
                    x.Email,
                    x.RecordDate,
                    x.State,
                    EstablishmentCount = x.EstablishmentList.Count,
                    TotalRevenue = x.EstablishmentList.Sum(e => e.Revenue),
                    QuantityEmployees = x.EstablishmentList.Sum(e => e.EmployeeNumber)
                })
                .OrderByDescending(c => c.EstablishmentCount)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Nombre|Municipio|Telefono|Correo|FechaRegistro|Estado|CantidadEstablecimientos|TotalIngresos|CantidadEmpleados");

            foreach (var c in reportMerchants)
            {
                sb.AppendLine($"{c.Name}|{c.Municipality}|{c.Phone}|{c.Email}|{c.RecordDate:yyyy-MM-dd}|{c.State}|{c.EstablishmentCount}|{c.TotalRevenue}|{c.QuantityEmployees}");
            }

            //var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            //return bytes;
            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return new MemoryStream(bytes);

        }

        public async Task<IEnumerable<string>> GetMerchantsWithMunicipalities()
        {
            if (!_cache.TryGetValue("municipalities", out object? cached) || cached is not List<string> municipalities)
            {
                municipalities = await _context.Merchants
                    .Select(m => m.Municipality)
                    .Distinct()
                    .OrderBy(mun => mun)
                    .ToListAsync();

                var cacheMunicipalitiesOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

                _cache.Set("municipalities", municipalities, cacheMunicipalitiesOptions);
            }

            return municipalities;
        }

        public async Task<Merchant> UpdateMerchant(int id, Merchant merchant)
        {
            try
            {
                _context.Entry(merchant).State = EntityState.Modified;
                return await _context.SaveChangesAsync().ContinueWith(t =>
                {
                    if (t.IsFaulted)
                    {
                        throw t.Exception ?? new Exception("An error occurred while updating the merchant.");
                    }
                    return merchant;
                });

            }
            catch (DbUpdateConcurrencyException)
            {
                if(!MerchantExists(id))
                {
                    throw new KeyNotFoundException($"Merchant with ID {id} not found");
                }
                else
                {
                    throw;
                }
            }
        }

        private bool MerchantExists(int id)
        {
            return _context.Merchants.Any(e => e.MerchantId == id);
        }
    }
}
