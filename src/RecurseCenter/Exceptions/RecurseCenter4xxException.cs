using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenter4xxException : RecurseCenterApiException
{
    public RecurseCenter4xxException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
