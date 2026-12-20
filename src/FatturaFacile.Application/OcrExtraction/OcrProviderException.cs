// <copyright file="OcrProviderException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>An engine could not be reached or refused the file; the next engine of the chain is tried.</summary>
public sealed class OcrProviderException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="OcrProviderException"/> class.</summary>
    public OcrProviderException()
        : this("provider_error")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OcrProviderException"/> class.</summary>
    /// <param name="reason">The short reason, kept in the job.</param>
    public OcrProviderException(string reason)
        : base(reason)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OcrProviderException"/> class.</summary>
    /// <param name="reason">The short reason, kept in the job.</param>
    /// <param name="innerException">The cause.</param>
    public OcrProviderException(string reason, Exception? innerException)
        : base(reason, innerException)
    {
    }
}
