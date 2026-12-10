using FinWise.Communication.Responses;
using FinWise.Exception;
using FinWise.Exception.ExceptionBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FinWise.API.Controllers.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext Context)
        {
            //Aqui eu estou verificando se a exceção lançada é do tipo ErrorOnValidationException,
            //que é uma exceção personalizada que indica que houve erros de validação durante o registro do usuário.
            //Se for esse o caso, eu estou configurando o código de status da resposta HTTP para 400 (Bad Request)
            //e criando um objeto ResponseErrorJson com as mensagens de erro de validação obtidas da exceção.
            //Em seguida, eu estou definindo o resultado da ação como um BadRequestObjectResult contendo o objeto ResponseErrorJson.
            if (Context.Exception is ErrorOnValidationException errorOnValidationException)
            {
                Context.HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

                Context.Result = new BadRequestObjectResult(
                    new ResponseErrorJson(
                        errorOnValidationException.GetValidationErrors()));
            }

            //Aqui, caso o erro não seja do tipo ErrorOnValidationException,
            //eu estou configurando o código de status da resposta HTTP para 500 (Internal Server Error)
            else
            {
                Context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

                Context.Result = new ObjectResult(ResourceMessagesException.UNKNOWN_ERROR);
            }
        }
    }
}
