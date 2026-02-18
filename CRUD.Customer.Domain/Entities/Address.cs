namespace CRUD.Customer.Domain.Entities
{
    public class Address
    {
        public int id { get; set; }
        public int customer_code { get; set; }
        public string address_type { get; set; } = string.Empty;
        public string address_line { get; set; } = string.Empty;
        public bool is_active { get; set; }
    }
}
