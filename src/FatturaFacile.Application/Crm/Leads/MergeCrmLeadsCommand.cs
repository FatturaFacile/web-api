// <copyright file="MergeCrmLeadsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Merges a duplicate into a lead.</summary>
public sealed record MergeCrmLeadsCommand : ICommand<CrmLeadDto>, ITransactionalRequest
{
    /// <summary>Gets the surviving lead.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the lead merged into it.</summary>
    public Guid? DuplicateId { get; init; }
}
