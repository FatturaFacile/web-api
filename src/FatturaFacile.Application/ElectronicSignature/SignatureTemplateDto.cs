// <copyright file="SignatureTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A signature template as the API shows it.</summary>
public sealed class SignatureTemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the kind of document.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the tier required.</summary>
    public string RequiredLevel { get; init; } = string.Empty;

    /// <summary>Gets the legal framework.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the provider configuration.</summary>
    public Guid? ProviderConfigId { get; init; }

    /// <summary>Gets the routing.</summary>
    public string RoutingMode { get; init; } = string.Empty;

    /// <summary>Gets the days the links live.</summary>
    public int ExpirationDays { get; init; }

    /// <summary>Gets the days before the expiry on which a reminder is sent.</summary>
    public IReadOnlyList<int> ReminderDays { get; init; } = [];

    /// <summary>Gets the amount from which the template applies.</summary>
    public decimal? MinAmount { get; init; }

    /// <summary>Gets the currency of the amount.</summary>
    public string? AmountCurrency { get; init; }

    /// <summary>Gets a value indicating whether the template is in use.</summary>
    public bool IsActive { get; init; }
}
