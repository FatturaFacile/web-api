// <copyright file="DecideCrmQuoteConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Approves or rejects a quote pending approval.</summary>
public sealed record DecideCrmQuoteConfigurationCommand : ICommand<CrmQuoteConfigurationDto>
{
    /// <summary>Gets the quote.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the decision: "approved" or "rejected".</summary>
    public string? Decision { get; init; }

    /// <summary>Gets the reason of a rejection.</summary>
    public string? Reason { get; init; }
}
