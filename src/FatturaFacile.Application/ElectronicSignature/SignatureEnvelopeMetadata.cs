// <copyright file="SignatureEnvelopeMetadata.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The facts of an envelope that are kept in its JSON metadata.</summary>
public sealed class SignatureEnvelopeMetadata
{
    /// <summary>Gets or sets the days before the expiry on which a reminder is sent.</summary>
    [JsonPropertyName("reminder_days")]
    public IReadOnlyList<int> ReminderDays { get; set; } = [];

    /// <summary>Gets or sets the amount of the document.</summary>
    [JsonPropertyName("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Gets or sets the currency of the amount.</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>Gets or sets the template the envelope was made from.</summary>
    [JsonPropertyName("template_id")]
    public Guid? TemplateId { get; set; }

    /// <summary>Gets or sets a value indicating whether the signatures are test signatures.</summary>
    [JsonPropertyName("sandbox")]
    public bool Sandbox { get; set; }
}
