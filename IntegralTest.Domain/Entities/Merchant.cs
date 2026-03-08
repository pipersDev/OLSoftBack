using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegralTest.Domain.Entities
{
    public class Merchant
    {
        public int MerchantId { get; set; }
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;
        public string Municipality { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime RecordDate { get; set; }
        public string State { get; set; } = "Active";
        public DateTime? UpdateDate { get; set; }
        public string? UpdateUser { get; set; }

        public ICollection<Establishment> EstablishmentList { get; set; } = new List<Establishment>();
    }

}
