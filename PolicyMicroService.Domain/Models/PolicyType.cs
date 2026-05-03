using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolicyMicroService.Domain.Models
{
    public class PolicyType
    {
        [Key]
        public int PolicyTypeId { get; set; }

        public string PolicyTypeName { get; set; }

        public string Discription { get; set; }

        public bool IsDeleted { get; set; } = false;

        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? DeletedBy { get; set; }

        public DateTime? DeletedAt { get; set; }


    }
}
