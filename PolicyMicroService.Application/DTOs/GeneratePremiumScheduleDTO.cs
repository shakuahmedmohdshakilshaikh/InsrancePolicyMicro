using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolicyMicroService.Application.DTOs
{
    public class GeneratePremiumScheduleDTO
    {
        public int PolicyId { get; set; }
        public DateOnly StartedDate { get; set; }
        public decimal PremiumAmount { get; set; }
        public int NumberOfInstallments { get; set; }
    }
}
