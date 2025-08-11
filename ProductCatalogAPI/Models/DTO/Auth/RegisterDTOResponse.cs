using System.ComponentModel.DataAnnotations;

namespace ProductCatalogAPI.Models.DTO.Auth
{
    public class RegisterDTOResponse
    {
        [DataType(DataType.Text)]
        public string Name { get; set; }
        [DataType(DataType.Text)]
        public string LastName { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
    }
}
