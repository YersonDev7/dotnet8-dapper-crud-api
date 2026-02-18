namespace CRUD.Customer.Application.DTOs.Customers
{
    public class AddressUpdateDto
    {
        public int id { get; set; }
        public string address_type { get; set; } = string.Empty;
        public string address_line { get; set; } = string.Empty;
    }
}
