using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenterRateLimitException : RecurseCenter4xxException
{
    public RecurseCenterRateLimitException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
