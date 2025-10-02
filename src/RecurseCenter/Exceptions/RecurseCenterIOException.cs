using System;
using System.Net.Http;

namespace RecurseCenter.Exceptions;

public class RecurseCenterIOException : RecurseCenterException
{
    public new HttpRequestException InnerException
    {
        get
        {
            if (base.InnerException == null)
            {
                throw new ArgumentNullException();
            }
            return (HttpRequestException)base.InnerException;
        }
    }

    public RecurseCenterIOException(string message, HttpRequestException? innerException = null)
        : base(message, innerException) { }
}
