namespace CRUD.Customer.Application.DTOs.Genders
{
    public class GenderUpdateDto
    {
        public string code { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public bool is_active { get; set; }
    }
}
