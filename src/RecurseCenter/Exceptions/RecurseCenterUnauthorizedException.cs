using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenterUnauthorizedException : RecurseCenter4xxException
{
    public RecurseCenterUnauthorizedException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
