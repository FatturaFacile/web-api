// <copyright file="MergeCrmDuplicateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Merges the two leads of a duplicate candidate.</summary>
public sealed record MergeCrmDuplicateCommand : ICommand<CrmDuplicateMergeDto>, ITransactionalRequest
{
    /// <summary>Gets the candidate.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the survivor: "lead" or "candidate".</summary>
    public string? Survivor { get; init; }

    /// <summary>Gets the side each field is taken from.</summary>
    public IReadOnlyDictionary<string, string>? FieldChoices { get; init; }
}
