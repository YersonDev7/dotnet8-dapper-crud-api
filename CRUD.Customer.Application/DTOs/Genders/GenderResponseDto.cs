namespace CRUD.Customer.Application.DTOs.Genders
{
    public class GenderResponseDto
    {
        public int id { get; set; }
        public string code { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public bool is_active { get; set; }
    }
}
