// <copyright file="TenantSettingsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Settings.TenantSettings;
using FluentValidation;

namespace FatturaFacile.Api.Settings;

/// <summary>
/// The fields of a tenant settings request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class TenantSettingsPayload
{
    private readonly JsonFieldReader _reader;

    private TenantSettingsPayload(JsonFieldReader reader)
    {
        _reader = reader;
    }

    /// <summary>
    /// Gets the JSON type errors, keyed by field.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> TypeErrors => _reader.TypeErrors;

    private Optional<string?> Name { get; init; }

    private Optional<string?> LegalName { get; init; }

    private Optional<string?> FiscalCode { get; init; }

    private Optional<string?> VatNumber { get; init; }

    private Optional<string?> UidNumber { get; init; }

    private Optional<string?> Country { get; init; }

    private Optional<string?> DefaultCurrency { get; init; }

    private Optional<string?> Iban { get; init; }

    private Optional<string?> QrIban { get; init; }

    private Optional<string?> QrrPrefix { get; init; }

    private Optional<string?> DefaultReferenceType { get; init; }

    private Optional<string?> QrBillPerforation { get; init; }

    private Optional<string?> SdiCode { get; init; }

    private Optional<string?> PecEmail { get; init; }

    private Optional<string?> CustomsApprovedExporterNumber { get; init; }

    private Optional<string?> RexExporterNumber { get; init; }

    private Optional<string?> EoriNumber { get; init; }

    private Optional<IReadOnlyDictionary<string, JsonElement>?> Settings { get; init; }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are collected in <see cref="TypeErrors"/>.</returns>
    public static TenantSettingsPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new TenantSettingsPayload(reader)
        {
            Name = reader.ReadString(body, "name"),
            LegalName = reader.ReadString(body, "legal_name"),
            FiscalCode = reader.ReadString(body, "fiscal_code"),
            VatNumber = reader.ReadString(body, "vat_number"),
            UidNumber = reader.ReadString(body, "uid_number"),
            Country = reader.ReadString(body, "country"),
            DefaultCurrency = reader.ReadString(body, "default_currency"),
            Iban = reader.ReadString(body, "iban"),
            QrIban = reader.ReadString(body, "qr_iban"),
            QrrPrefix = reader.ReadString(body, "qrr_prefix"),
            DefaultReferenceType = reader.ReadString(body, "default_reference_type"),
            QrBillPerforation = reader.ReadString(body, "qr_bill_perforation"),
            SdiCode = reader.ReadString(body, "sdi_code"),
            PecEmail = reader.ReadString(body, "pec_email"),
            CustomsApprovedExporterNumber = reader.ReadString(body, "customs_approved_exporter_number"),
            RexExporterNumber = reader.ReadString(body, "rex_exporter_number"),
            EoriNumber = reader.ReadString(body, "eori_number"),
            Settings = reader.ReadObject(body, "settings"),
        };
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">The payload has type errors.</exception>
    public Task<T> EnsureTypesAsync<T>(T command, IValidator<T> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the update command.
    /// </summary>
    /// <returns>The command.</returns>
    public UpdateTenantSettingsCommand ToCommand() => new()
    {
        Name = Name,
        LegalName = LegalName,
        FiscalCode = FiscalCode,
        VatNumber = VatNumber,
        UidNumber = UidNumber,
        Country = Country,
        DefaultCurrency = DefaultCurrency,
        Iban = Iban,
        QrIban = QrIban,
        QrrPrefix = QrrPrefix,
        DefaultReferenceType = DefaultReferenceType,
        QrBillPerforation = QrBillPerforation,
        SdiCode = SdiCode,
        PecEmail = PecEmail,
        CustomsApprovedExporterNumber = CustomsApprovedExporterNumber,
        RexExporterNumber = RexExporterNumber,
        EoriNumber = EoriNumber,
        Settings = Settings,
    };
}
