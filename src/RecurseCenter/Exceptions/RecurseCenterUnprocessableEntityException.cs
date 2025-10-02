using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenterUnprocessableEntityException : RecurseCenter4xxException
{
    public RecurseCenterUnprocessableEntityException(HttpRequestException? innerException = null)
        : base(innerException) { }
}
