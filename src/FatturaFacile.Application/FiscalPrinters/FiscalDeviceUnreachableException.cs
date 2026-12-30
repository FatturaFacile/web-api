// <copyright file="FiscalDeviceUnreachableException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A device or cloud service did not answer.</summary>
public sealed class FiscalDeviceUnreachableException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="FiscalDeviceUnreachableException"/> class.</summary>
    public FiscalDeviceUnreachableException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FiscalDeviceUnreachableException"/> class.</summary>
    /// <param name="message">The message.</param>
    public FiscalDeviceUnreachableException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FiscalDeviceUnreachableException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public FiscalDeviceUnreachableException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Gets a value indicating whether the device may have received the data, so it may have printed.</summary>
    public bool MayHaveReached { get; init; }
}
