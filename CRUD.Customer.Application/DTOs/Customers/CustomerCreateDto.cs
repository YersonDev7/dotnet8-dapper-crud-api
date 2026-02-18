namespace CRUD.Customer.Application.DTOs.Customers
{
    public class CustomerCreateDto
    {
        public string doc_type { get; set; } = string.Empty;
        public string doc_number { get; set; } = string.Empty;
        public string given_names { get; set; } = string.Empty;
        public string first_surname { get; set; } = string.Empty;
        public string second_surname { get; set; } = string.Empty;
        public string gender { get; set; } = string.Empty;
        public DateTime birth_date { get; set; }
        public string email { get; set; } = string.Empty;
        public List<PhoneCreateDto> phones { get; set; } = new();
        public List<AddressCreateDto> addresses { get; set; } = new();
    }
}
