using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenterForbiddenException : RecurseCenter4xxException
{
    public RecurseCenterForbiddenException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
