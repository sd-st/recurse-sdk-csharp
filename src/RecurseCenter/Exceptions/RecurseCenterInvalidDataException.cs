using System;

namespace RecurseCenter.Exceptions;

public class RecurseCenterInvalidDataException : RecurseCenterException
{
    public RecurseCenterInvalidDataException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
