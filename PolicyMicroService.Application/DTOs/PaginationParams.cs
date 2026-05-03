using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMicroServicesProject.Application.DTOs
{
    
        public class PaginationParams
        {
            public int PageNumber { get; set; } = 1;

            private int pageSize = 10;
            public int PageSize
            {
                get => pageSize;
                set => pageSize = value > 50 ? 50 : value;
            }
        }
    }
