using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenterUnexpectedStatusCodeException : RecurseCenterApiException
{
    public RecurseCenterUnexpectedStatusCodeException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
