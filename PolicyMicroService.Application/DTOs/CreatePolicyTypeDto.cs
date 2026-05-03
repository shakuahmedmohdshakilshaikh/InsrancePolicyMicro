using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolicyMicroService.Application.DTOs
{
    public class CreatePolicyTypeDto
    {
        public string PolicyTypeName { get; set; }
        public string Discription { get; set; }
        public string CreatedBy { get; set; }
    }
}
