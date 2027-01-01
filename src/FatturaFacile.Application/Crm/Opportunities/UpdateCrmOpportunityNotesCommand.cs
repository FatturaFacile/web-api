// <copyright file="UpdateCrmOpportunityNotesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Writes the notes of a deal.</summary>
public sealed record UpdateCrmOpportunityNotesCommand : ICommand<CrmOpportunityDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets a value indicating whether the record has the "append" flag.</summary>
    public bool Append { get; init; }
}
