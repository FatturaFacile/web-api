// <copyright file="TenantSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Settings.TenantSettings;

/// <summary>
/// The organization settings of the active tenant as exposed by the API (the non-secret columns of "tenants").
/// </summary>
public sealed record TenantSettingsDto
{
    /// <summary>
    /// Gets the tenant identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the registered legal name.
    /// </summary>
    public string LegalName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Italian fiscal code.
    /// </summary>
    public string? FiscalCode { get; init; }

    /// <summary>
    /// Gets the VAT number.
    /// </summary>
    public string? VatNumber { get; init; }

    /// <summary>
    /// Gets the Swiss UID number.
    /// </summary>
    public string? UidNumber { get; init; }

    /// <summary>
    /// Gets the country.
    /// </summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>
    /// Gets the default currency.
    /// </summary>
    public string DefaultCurrency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the IBAN.
    /// </summary>
    public string? Iban { get; init; }

    /// <summary>
    /// Gets the QR-IBAN.
    /// </summary>
    public string? QrIban { get; init; }

    /// <summary>
    /// Gets the QR reference prefix.
    /// </summary>
    public string? QrrPrefix { get; init; }

    /// <summary>
    /// Gets the QR-bill payment reference type.
    /// </summary>
    public string DefaultReferenceType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the QR-bill perforation style.
    /// </summary>
    public string QrBillPerforation { get; init; } = string.Empty;

    /// <summary>
    /// Gets the SDI recipient code.
    /// </summary>
    public string? SdiCode { get; init; }

    /// <summary>
    /// Gets the certified e-mail (PEC) address.
    /// </summary>
    public string? PecEmail { get; init; }

    /// <summary>
    /// Gets the customs approved exporter number.
    /// </summary>
    public string? CustomsApprovedExporterNumber { get; init; }

    /// <summary>
    /// Gets the REX exporter number.
    /// </summary>
    public string? RexExporterNumber { get; init; }

    /// <summary>
    /// Gets the EORI number.
    /// </summary>
    public string? EoriNumber { get; init; }

    /// <summary>
    /// Gets the lifecycle status in lower case ("active", "suspended", "archived").
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the tenant is in maintenance.
    /// </summary>
    public bool IsMaintenance { get; init; }

    /// <summary>
    /// Gets the commercial plan code.
    /// </summary>
    public string PlanCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the yearly document quota in points, or <see langword="null"/> when it is not enforced.
    /// </summary>
    public decimal? DocumentQuotaPoints { get; init; }

    /// <summary>
    /// Gets the maximum number of users.
    /// </summary>
    public int? MaxUsers { get; init; }

    /// <summary>
    /// Gets the maximum number of custom roles.
    /// </summary>
    public int? MaxCustomRoles { get; init; }

    /// <summary>
    /// Gets the free-form settings.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? Settings { get; init; }

    /// <summary>
    /// Gets the creation instant.
    /// </summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>
    /// Gets the last update instant.
    /// </summary>
    public DateTime? UpdatedAt { get; init; }
}
