using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegralTest.Domain.Entities
{
    public class Establishment
    {
        public int EstablishmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int EmployeeNumber { get; set; }
        public int MerchantId { get; set; }
        public Merchant Merchant { get; set; } = null!;
        public DateTime? UpdateDate { get; set; }
        public string? UpdateUser { get; set; }
    }

}
