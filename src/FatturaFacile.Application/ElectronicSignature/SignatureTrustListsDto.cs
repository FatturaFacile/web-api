// <copyright file="SignatureTrustListsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The trusted lists the validator relies on.</summary>
public sealed class SignatureTrustListsDto
{
    /// <summary>Gets the state of every list.</summary>
    public IReadOnlyList<SignatureTrustSourceDto> Sources { get; init; } = [];

    /// <summary>Gets the number of trust anchors of all the lists.</summary>
    public int TotalAnchors { get; init; }
}
