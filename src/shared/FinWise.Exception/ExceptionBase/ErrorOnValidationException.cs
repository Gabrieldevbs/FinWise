namespace FinWise.Exception.ExceptionBase
{
    public class ErrorOnValidationException : FinWiseException
    {
        private readonly List<string> _validationErrors;

        public ErrorOnValidationException(List<string> Errors)
        {
            _validationErrors = Errors;            
        }

        //Aqui eu estou criando um método público chamado GetValidationErrors
        //que retorna a lista de mensagens de erro de validação armazenadas
        //na variável privada _validationErrors. Esse método permite que outras
        //partes do código acessem as mensagens de erro de validação quando necessário.
        public List<string> GetValidationErrors()
        {
            return _validationErrors;
        }
    }
}
