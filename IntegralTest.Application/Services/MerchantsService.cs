using IntegralTest.Domain.Entities;
using IntegralTest.Application.Interfaces;
using IntegralTest.Infrastructure.Interfaces;

namespace IntegralTest.Application.Services
{
    public class MerchantsService: IMerchants
    {
        private readonly IMerchant _IMerchants;

        public MerchantsService(IMerchant merchantService)
        {
            _IMerchants = merchantService ?? throw new ArgumentNullException(nameof(merchantService));
        }

        public Task<Merchant> CreateMerchant(User user, Merchant merchant)
        {
            return _IMerchants.CreateMerchant(user, merchant);
        }

        public Task<Merchant> DeleteMerchant(int merchantId)
        {
            return _IMerchants.DeleteMerchant(merchantId);
        }

        public Task<Merchant> GetMerchantById(int merchantId)
        {
            return _IMerchants.GetMerchantById(merchantId);
        }

        public Task<IEnumerable<Merchant>> GetMerchants()
        {
            return _IMerchants.GetMerchants();
        }

        public Task<object> GetMerchantsReport()
        {
            return _IMerchants.GetMerchantsReport();
        }

        public Task<IEnumerable<string>> GetMerchantsWithMunicipalities()
        {
            return _IMerchants.GetMerchantsWithMunicipalities();
        }

        public Task<Merchant> UpdateMerchant(int id, Merchant merchant)
        {
            return _IMerchants.UpdateMerchant(id, merchant);
        }
    }
}
