using System;
using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenterException : Exception
{
    public RecurseCenterException(string message, Exception? innerException = null)
        : base(message, innerException) { }

    protected RecurseCenterException(HttpRequestException? innerException)
        : base(null, innerException) { }
}
