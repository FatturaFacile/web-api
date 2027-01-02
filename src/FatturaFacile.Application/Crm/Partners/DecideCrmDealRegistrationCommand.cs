// <copyright file="DecideCrmDealRegistrationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Approves, rejects or wins a deal registration.</summary>
public sealed record DecideCrmDealRegistrationCommand : ICommand<CrmDealRegistrationDto>, ITransactionalRequest
{
    /// <summary>Gets the registration.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the status asked for: approved, rejected or won.</summary>
    public string? Decision { get; init; }

    /// <summary>Gets the reason of a rejection.</summary>
    public string? Reason { get; init; }
}
