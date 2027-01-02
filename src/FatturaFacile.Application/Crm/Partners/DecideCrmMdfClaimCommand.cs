// <copyright file="DecideCrmMdfClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Approves, rejects or pays a claim.</summary>
public sealed record DecideCrmMdfClaimCommand : ICommand<CrmMdfClaimDto>, ITransactionalRequest
{
    /// <summary>Gets the claim.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the status asked for: approved, rejected or paid.</summary>
    public string? Decision { get; init; }

    /// <summary>Gets the reason of a rejection.</summary>
    public string? Reason { get; init; }
}
