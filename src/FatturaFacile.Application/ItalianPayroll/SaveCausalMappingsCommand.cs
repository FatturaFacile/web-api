// <copyright file="SaveCausalMappingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Saves the codes a consultant format uses for the attendance causal codes; the result is every code saved for the format, by causal code.</summary>
public sealed record SaveCausalMappingsCommand : ICommand<IReadOnlyDictionary<string, string>>, ITransactionalRequest
{
    /// <summary>Gets the consultant format.</summary>
    public string? ConsultantFormat { get; init; }

    /// <summary>Gets the codes.</summary>
    public IReadOnlyList<CausalMappingInput>? Mappings { get; init; }
}
