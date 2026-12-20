// <copyright file="PreservationTimestampException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The time stamp authority could not be reached or its answer was not a valid time stamp.</summary>
public sealed class PreservationTimestampException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="PreservationTimestampException"/> class.</summary>
    public PreservationTimestampException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PreservationTimestampException"/> class.</summary>
    /// <param name="message">The message.</param>
    public PreservationTimestampException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PreservationTimestampException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public PreservationTimestampException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
