using IntegralTest.Domain.Entities;

namespace IntegralTest.Infrastructure.Interfaces
{
    public interface IMerchant
    {
        Task<IEnumerable<Merchant>> GetMerchants();
        Task<IEnumerable<string>> GetMerchantsWithMunicipalities();
        Task<object> GetMerchantsReport();
        Task<Merchant> GetMerchantById(int merchantId);
        Task<Merchant> CreateMerchant(User user, Merchant merchant);
        Task<Merchant> UpdateMerchant(int id, Merchant merchant);
        Task<Merchant> DeleteMerchant(int merchantId);
    }
}
