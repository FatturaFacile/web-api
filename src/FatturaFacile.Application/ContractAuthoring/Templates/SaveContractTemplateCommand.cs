// <copyright file="SaveContractTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Creates a contract template (no identifier) or changes the fields of one that are sent (Laravel "ContractTemplateService::save").
/// Sending clauses replaces the ordered list; an active template only holds approved clauses.
/// </summary>
/// <param name="Id">The template to change, or null to create one.</param>
public sealed record SaveContractTemplateCommand(Guid? Id) : ICommand<ContractTemplateDto>, ITransactionalRequest
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the kind of contract: customer, supplier, or null for both.</summary>
    public Optional<string?> ContractKind { get; init; }

    /// <summary>Gets the state: draft (when not sent on creation), active or archived.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the declared variables, up to 100.</summary>
    public Optional<IReadOnlyList<ContractTemplateVariableInput>?> Variables { get; init; }

    /// <summary>Gets the clauses in position order, 1 to 200.</summary>
    public Optional<IReadOnlyList<ContractTemplateClauseInput>?> Clauses { get; init; }
}
