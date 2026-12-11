// <copyright file="ContractSignatureProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// The signature providers of the company. Only the built-in one exists: Laravel adds the providers that other modules tag, and
/// no such module is ported.
/// </summary>
public static class ContractSignatureProviders
{
    /// <summary>Gets the names of the providers that can be used.</summary>
    public static IReadOnlyList<string> Names { get; } = [ContractSignatureRequest.InternalProvider];
}
