using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenterBadRequestException : RecurseCenter4xxException
{
    public RecurseCenterBadRequestException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
