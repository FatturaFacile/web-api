// <copyright file="ICustomsSignatureVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Checks the signature of a message of customs; a host may register its own.</summary>
public interface ICustomsSignatureVerifier
{
    /// <summary>Checks a signed message.</summary>
    /// <param name="envelope">The message, <see langword="null"/> when there is none.</param>
    /// <returns>The outcome.</returns>
    public CustomsSignatureCheck Verify(ReadOnlyMemory<byte>? envelope);
}
