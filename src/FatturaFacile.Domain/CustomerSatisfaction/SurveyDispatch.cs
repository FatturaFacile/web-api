// <copyright file="SurveyDispatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// One survey invitation: scheduled, sent, answered, throttled by the fatigue rules or failed. Every decision is kept.
/// </summary>
public sealed class SurveyDispatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest kind of source record.</summary>
    public const int SourceTypeMaxLength = 60;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the rule.</summary>
    public Guid SurveyTemplateId { get; set; }

    /// <summary>Gets or sets the customer contact.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the ERP event.</summary>
    public string TriggerEvent { get; set; } = SurveyVocabulary.TicketClosed;

    /// <summary>Gets or sets the kind of the source record.</summary>
    public string? SourceEntityType { get; set; }

    /// <summary>Gets or sets the source record.</summary>
    public Guid? SourceEntityId { get; set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = SurveyVocabulary.Email;

    /// <summary>Gets or sets the locale of the texts.</summary>
    public string Locale { get; set; } = "en";

    /// <summary>Gets or sets the secret of the public link.</summary>
    public string DispatchToken { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = SurveyVocabulary.Scheduled;

    /// <summary>Gets or sets why the invitation was held back.</summary>
    public string? ThrottleReason { get; set; }

    /// <summary>Gets or sets when it is due.</summary>
    public DateTime? ScheduledFor { get; set; }

    /// <summary>Gets or sets when it was sent.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets when it was answered.</summary>
    public DateTime? RespondedAt { get; set; }

    /// <summary>Gets or sets the decision details.</summary>
    public SurveyDispatchMetadata Metadata { get; set; } = new();

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
