// <copyright file="RecordCrmLeadBehaviorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Counts an email opening, a catalog download or a site visit.</summary>
public sealed record RecordCrmLeadBehaviorCommand : ICommand<CrmLeadDto>, ITransactionalRequest
{
    /// <summary>Gets the lead.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the behaviour.</summary>
    public string? Event { get; init; }

    /// <summary>Gets how many times, once when missing.</summary>
    public int? Count { get; init; }
}
