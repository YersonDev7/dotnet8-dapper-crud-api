namespace CRUD.Customer.Application.DTOs.Customers
{
    public class PhoneResponseDto
    {
        public int id { get; set; }
        public int customer_code { get; set; }
        public string phone_type { get; set; } = string.Empty;
        public long phone_number { get; set; }
        public bool is_active { get; set; }
    }
}
