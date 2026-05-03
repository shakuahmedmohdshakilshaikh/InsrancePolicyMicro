using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolicyMicroService.Domain.Models
{
    public class Policy
    {
        [Key]
        public int PolicyId { get; set; }

        public string PolicyNumber { get; set; }

        public int CustomerId { get; set; }

        [ForeignKey("PolicyType")]
        public int PolicyTypeId { get; set; }   

        public PolicyType PolicyType { get; set; }


        [Column(TypeName = "decimal(10,2)")]     
        public decimal PremiumAmount { get; set; }

        public int NumberOfInstallments { get; set; } = 12;

        public DateOnly StartedDate { get; set; }

        public DateOnly EndedDate { get; set; }

        public string Status { get; set; }

        public int MinAge { get; set; }

        public int MaxAge { get; set; }

        public bool IsDeleted { get; set; } = false;

        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? DeletedBy { get; set; }

        public DateTime? DeletedAt { get; set; }

    }
}
