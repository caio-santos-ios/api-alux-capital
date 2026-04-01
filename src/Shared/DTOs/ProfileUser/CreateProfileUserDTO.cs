using System.ComponentModel.DataAnnotations;
using api_alux_capital.src.Models;
namespace api_alux_capital.src.Shared.DTOs
{
    public class CreateProfileUserDTO : RequestDTO
    {
        [Required(ErrorMessage = "O Nome é obrigatório.")]
        [Display(Order = 1)]
        public string Name {get;set;} = string.Empty;
        public string Description {get;set;} = string.Empty;
        public List<Module> Modules {get;set;} = [];
    }
}