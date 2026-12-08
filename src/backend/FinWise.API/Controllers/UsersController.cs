using FinWise.Application.UseCase.User.Register;
using FinWise.Communication.Requests;
using Microsoft.AspNetCore.Mvc;

namespace FinWise.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        /* Coloquei esse tipo de dado no parâmetro para receber os dados do usuário no corpo da 
           requisição, pois coloquei os dados que eu preciso para fazer a requisição de registro 
           do usuário que são: Nome, Email e Senha. E o frombody específica que os dados vão vir
           do corpo da requisição */

        [HttpPost]
        public IActionResult RegisterUserAccount([FromBody] RequestRegisterUserAccountJson Request) 
        {
            // Lógica para registrar um usuário...

            // Usando o UseCase como regra para registrar o usuário
            var UseCase = new UserRegisterAccountUseCase();
            UseCase.ExecuteRegisterAccount(Request);

            return Created();
        }
    }
}
