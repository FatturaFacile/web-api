// <copyright file="UpdateTenantSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.TenantSettings;

/// <summary>
/// Updates the organization settings of the active tenant ("PUT /api/v1/settings/tenant"). Only the supplied fields
/// change; an explicit null clears a nullable field and leaves a mandatory one unchanged.
/// </summary>
public sealed record UpdateTenantSettingsCommand : ICommand<TenantSettingsDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the display name.
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the registered legal name.
    /// </summary>
    public Optional<string?> LegalName { get; init; }

    /// <summary>
    /// Gets the Italian fiscal code.
    /// </summary>
    public Optional<string?> FiscalCode { get; init; }

    /// <summary>
    /// Gets the VAT number.
    /// </summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>
    /// Gets the Swiss UID number.
    /// </summary>
    public Optional<string?> UidNumber { get; init; }

    /// <summary>
    /// Gets the country.
    /// </summary>
    public Optional<string?> Country { get; init; }

    /// <summary>
    /// Gets the default currency.
    /// </summary>
    public Optional<string?> DefaultCurrency { get; init; }

    /// <summary>
    /// Gets the IBAN.
    /// </summary>
    public Optional<string?> Iban { get; init; }

    /// <summary>
    /// Gets the QR-IBAN.
    /// </summary>
    public Optional<string?> QrIban { get; init; }

    /// <summary>
    /// Gets the QR reference prefix.
    /// </summary>
    public Optional<string?> QrrPrefix { get; init; }

    /// <summary>
    /// Gets the QR-bill payment reference type.
    /// </summary>
    public Optional<string?> DefaultReferenceType { get; init; }

    /// <summary>
    /// Gets the QR-bill perforation style.
    /// </summary>
    public Optional<string?> QrBillPerforation { get; init; }

    /// <summary>
    /// Gets the SDI recipient code.
    /// </summary>
    public Optional<string?> SdiCode { get; init; }

    /// <summary>
    /// Gets the certified e-mail (PEC) address.
    /// </summary>
    public Optional<string?> PecEmail { get; init; }

    /// <summary>
    /// Gets the customs approved exporter number.
    /// </summary>
    public Optional<string?> CustomsApprovedExporterNumber { get; init; }

    /// <summary>
    /// Gets the REX exporter number.
    /// </summary>
    public Optional<string?> RexExporterNumber { get; init; }

    /// <summary>
    /// Gets the EORI number.
    /// </summary>
    public Optional<string?> EoriNumber { get; init; }

    /// <summary>
    /// Gets the free-form settings to merge into the stored ones.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> Settings { get; init; }
}
