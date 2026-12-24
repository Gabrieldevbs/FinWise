using System;
using System.Collections.Generic;
using System.Text;

namespace FinWise.Communication.Responses
{
    public class ResponseTokensJson
    {
        string AccessToken { get; set; } = string.Empty;
        string RefreshToken { get; set; } = string.Empty;
    }
}
