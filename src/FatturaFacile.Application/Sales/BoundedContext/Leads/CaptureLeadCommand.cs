// <copyright file="CaptureLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Leads;

/// <summary>
/// Captures and scores an omnichannel lead ("POST /api/v1/sales-bounded-context/leads").
/// </summary>
public sealed record CaptureLeadCommand : ICommand<SbcOmnichannelLeadDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the lead code.
    /// </summary>
    public Optional<string?> LeadCode { get; init; }

    /// <summary>
    /// Gets the source channel.
    /// </summary>
    public Optional<string?> SourceChannel { get; init; }

    /// <summary>
    /// Gets the full name (required).
    /// </summary>
    public Optional<string?> FullName { get; init; }

    /// <summary>
    /// Gets the company name.
    /// </summary>
    public Optional<string?> CompanyName { get; init; }

    /// <summary>
    /// Gets the email.
    /// </summary>
    public Optional<string?> Email { get; init; }

    /// <summary>
    /// Gets the phone.
    /// </summary>
    public Optional<string?> Phone { get; init; }

    /// <summary>
    /// Gets the country.
    /// </summary>
    public Optional<string?> Country { get; init; }

    /// <summary>
    /// Gets the fiscal identifier.
    /// </summary>
    public Optional<string?> FiscalIdentifier { get; init; }

    /// <summary>
    /// Gets the demographic score.
    /// </summary>
    public Optional<int?> DemographicScore { get; init; }

    /// <summary>
    /// Gets the behavioral score.
    /// </summary>
    public Optional<int?> BehavioralScore { get; init; }

    /// <summary>
    /// Gets the firmographic score.
    /// </summary>
    public Optional<int?> FirmographicScore { get; init; }

    /// <summary>
    /// Gets the lifecycle stage.
    /// </summary>
    public Optional<string?> LifecycleStage { get; init; }

    /// <summary>
    /// Gets the assigned rep name.
    /// </summary>
    public Optional<string?> AssignedRepName { get; init; }

    /// <summary>
    /// Gets the assigned territory.
    /// </summary>
    public Optional<string?> AssignedTerritory { get; init; }

    /// <summary>
    /// Gets the UTM metadata.
    /// </summary>
    public Optional<JsonElement?> UtmMetadata { get; init; }
}
