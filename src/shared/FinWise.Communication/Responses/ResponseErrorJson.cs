using System;
using System.Collections.Generic;
using System.Text;

namespace FinWise.Communication.Responses
{
    public class ResponseErrorJson
    {
        public List<string> Errors { get; private set; }

        public ResponseErrorJson(List<string> ErrorsList)
        {
            Errors = ErrorsList;
        }

        public ResponseErrorJson(string ErrorMessage)
        {
            Errors = [ErrorMessage];
        }
    }
}
