// <copyright file="CreateContractVersionFromTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Assembles the clauses of an active template into the next version of a contract text: approved clauses only, optional ones
/// on request, a fallback wording by rank, with the variables replaced.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="TemplateId">The template.</param>
/// <param name="Variables">The values of the template variables by name; each is a string, a number, a boolean or null.</param>
/// <param name="IncludeOptional">The template clauses to keep although they are optional.</param>
/// <param name="FallbackRanks">The rank (1 to 50) of the fallback wording to use, by clause.</param>
public sealed record CreateContractVersionFromTemplateCommand(
    string Kind,
    Guid ContractId,
    Guid? TemplateId,
    IReadOnlyDictionary<string, JsonElement>? Variables,
    IReadOnlyList<Guid>? IncludeOptional,
    IReadOnlyDictionary<Guid, int>? FallbackRanks) : ICommand<ContractDocumentVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the kind of contract of the route: empty while only the body is bound, which carries none.</summary>
    public string Kind { get; init; } = Kind ?? string.Empty;
}
