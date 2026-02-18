namespace CRUD.Customer.Application.DTOs.Customers
{
    public class PhoneUpdateDto
    {
        public int id { get; set; }
        public string phone_type { get; set; } = string.Empty;
        public string phone_number { get; set; } = string.Empty;
    }
}
