using CRUD.Customer.Domain.Entities;

namespace CRUD.Customer.Application.DTOs.Customers
{
    public class CustomerUpdateDto
    {
        public string doc_type { get; set; } = string.Empty;
        public string doc_number { get; set; } = string.Empty;
        public string given_names { get; set; } = string.Empty;
        public string first_surname { get; set; } = string.Empty;
        public string second_surname { get; set; } = string.Empty;
        public string gender { get; set; } = string.Empty;
        public DateTime birth_date { get; set; }
        public string email { get; set; } = string.Empty;
        public bool is_active { get; set; }
        public List<PhoneUpdateDto> Phones { get; set; } = new();
        public List<AddressUpdateDto> Addresses { get; set; } = new();
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}
