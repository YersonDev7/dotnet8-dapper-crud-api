namespace CRUD.Customer.Application.DTOs.DocumentTypes
{
    public class DocumentTypeUpdateDto
    {
        public string code { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public bool is_active { get; set; }
    }
}