namespace CRUD.Customer.Domain.Entities
{
    public class Customer
    {
        public int code { get; set; }
        public int doc_type_id { get; set; }
        public string doc_number { get; set; } = string.Empty;
        public string given_names { get; set; } = string.Empty;
        public string first_surname { get; set; } = string.Empty;
        public string second_surname { get; set; } = string.Empty;
        public int gender_id { get; set; }
        public DateTime birth_date { get; set; }
        public string email { get; set; } = string.Empty;
        public bool is_active { get; set; }
        public List<Phone> Phones { get; set; } = new();
        public List<Address> Addresses { get; set; } = new();
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}
