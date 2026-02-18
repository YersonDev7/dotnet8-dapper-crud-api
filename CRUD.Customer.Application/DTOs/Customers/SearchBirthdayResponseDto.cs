using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD.Customer.Application.DTOs.Customers
{
    public class SearchBirthdayResponseDto
    {
        public string birth_date { get; set; } = string.Empty;
        public string full_name { get; set; } = string.Empty;
    }
}
