using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenter5xxException : RecurseCenterApiException
{
    public RecurseCenter5xxException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
