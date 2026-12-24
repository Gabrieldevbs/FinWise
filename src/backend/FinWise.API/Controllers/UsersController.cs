using FinWise.Application.UseCase.User.Register;
using FinWise.Communication.Requests;
using FinWise.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace FinWise.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        /* Coloquei esse tipo de dado no parâmetro para receber os dados do usuário no corpo da 
           requisição, pois coloquei os dados que eu preciso para fazer a requisição de registro 
           do usuário que são: Nome, Email e Senha. E o frombody específica que os dados vão vir
           do corpo da requisição */

        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisteredUserJson), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterUserAccount([FromBody] RequestRegisterUserAccountJson Request, [FromServices] IUserRegisterAccountUseCase UseCase) 
        {
            // Lógica para registrar um usuário...

            // Usando o UseCase como regra para registrar o usuário
            var Result = await UseCase.ExecuteRegisterAccount(Request);

            return Created(string.Empty, Result);
        }
    }
}
