// <copyright file="PreservationConservatorException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The conservator could not be reached or refused the batch.</summary>
public sealed class PreservationConservatorException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="PreservationConservatorException"/> class.</summary>
    public PreservationConservatorException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PreservationConservatorException"/> class.</summary>
    /// <param name="message">The message.</param>
    public PreservationConservatorException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PreservationConservatorException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public PreservationConservatorException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
