// <copyright file="CrmLeadCreated.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox.Contracts;

/// <summary>Version 1 of "crm.lead.created". The aggregate is the lead.</summary>
public sealed record CrmLeadCreated : DomainEvent
{
    /// <summary>The event type.</summary>
    public const string Name = "crm.lead.created";

    /// <summary>The contract version.</summary>
    public const int ContractVersion = 1;

    /// <inheritdoc/>
    public override string EventType => Name;

    /// <inheritdoc/>
    public override int Version => ContractVersion;

    /// <summary>Gets the company of the lead.</summary>
    public required string CompanyName { get; init; }

    /// <summary>Gets where the lead came from: "web", "referral", "campaign", "manual" or "other".</summary>
    public required string Source { get; init; }

    /// <summary>Gets the e-mail address of the contact person.</summary>
    public string? ContactEmail { get; init; }
}
