using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolicyMicroService.Application.DTOs
{
    public class PolicyWithCustomerDTO
    {
        public int PolicyId { get; set; }
        public string PolicyNumber { get; set; }
        public int CustomerId { get; set; }

        public int PolicyTypeId { get; set; }
        public string PolicyTypeName { get; set; }

        public decimal PremiumAmount { get; set; }
        public int NumberOfInstallments { get; set; }

        public DateOnly StartedDate { get; set; }
        public DateOnly EndedDate { get; set; }

        public string Status { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }

        public CustomerDTO Customer { get; set; }

    }
}
