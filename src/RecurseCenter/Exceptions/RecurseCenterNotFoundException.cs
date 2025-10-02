using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenterNotFoundException : RecurseCenter4xxException
{
    public RecurseCenterNotFoundException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
