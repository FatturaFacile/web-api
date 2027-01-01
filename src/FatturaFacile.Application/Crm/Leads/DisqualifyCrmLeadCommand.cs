// <copyright file="DisqualifyCrmLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Disqualifies a lead.</summary>
public sealed record DisqualifyCrmLeadCommand : ICommand<CrmLeadDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }
}
