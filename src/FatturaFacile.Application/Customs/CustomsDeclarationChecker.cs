// <copyright file="CustomsDeclarationChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Edec;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs;

/// <summary>
/// Checks a declaration before it leaves the application: presence and shape from the e-dec schema, codes from the code
/// tables valid on the day. An empty code table gives a warning, not an error. BAZG plausibility rules are not replicated.
/// </summary>
/// <param name="records">The code tables.</param>
/// <param name="parties">The parties of a declaration.</param>
/// <param name="clock">The clock.</param>
public sealed class CustomsDeclarationChecker(IRepository<CustomsMasterRecord> records, CustomsPartyReader parties, IDateTimeProvider clock)
{
    /// <summary>Checks a declaration.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="settings">The settings of the company, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The errors and the warnings.</returns>
    public Task<(IReadOnlyList<CustomsValidationIssue> Errors, IReadOnlyList<string> Warnings)> CheckAsync(
        CustomsDeclaration declaration,
        IReadOnlyList<CustomsDeclarationItem> lines,
        CustomsSettings? settings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(lines);
        return CheckCoreAsync(declaration, lines, settings, cancellationToken);
    }

    private static void CheckHeader(CustomsDeclaration declaration, List<CustomsValidationIssue> errors)
    {
        var required = RequiredHeader(declaration).Where(r => r.Missing);
        errors.AddRange(required.Select(r => new CustomsValidationIssue(r.Field, $"{r.Field} is required for a {declaration.DeclarationType} declaration.")));
    }

    private static (string Field, bool Missing)[] RequiredHeader(CustomsDeclaration declaration) => declaration.DeclarationType switch
    {
        CustomsDeclarationTypes.Import => [("consignee_contact_id", declaration.ConsigneeContactId is null), ("dispatch_country", declaration.DispatchCountry is null)],
        CustomsDeclarationTypes.Export => [("consignee_contact_id", declaration.ConsigneeContactId is null), ("destination_country", declaration.DestinationCountry is null)],
        _ => [("customs_office_number", declaration.CustomsOfficeNumber is null), ("dispatch_country", declaration.DispatchCountry is null), ("destination_country", declaration.DestinationCountry is null)],
    };

    private static void CheckCode(string field, string table, string? code, HashSet<string>? valid, List<CustomsValidationIssue> errors, List<string> warnings)
    {
        if (code is null)
        {
            return;
        }

        if (valid is null)
        {
            warnings.Add($"The table of {table} is empty: its codes were not checked.");
        }
        else if (!valid.Contains(code))
        {
            errors.Add(new CustomsValidationIssue(field, $"Code {code} is not valid on the declaration date."));
        }
    }

    private async Task<(IReadOnlyList<CustomsValidationIssue> Errors, IReadOnlyList<string> Warnings)> CheckCoreAsync(
        CustomsDeclaration declaration,
        IReadOnlyList<CustomsDeclarationItem> lines,
        CustomsSettings? settings,
        CancellationToken cancellationToken)
    {
        var errors = new List<CustomsValidationIssue>();
        var warnings = new List<string>();
        var day = declaration.DeclaredOn ?? DateOnly.FromDateTime(clock.UtcNow);
        CheckHeader(declaration, errors);
        await CheckCountriesAsync(declaration, day, errors, cancellationToken).ConfigureAwait(false);
        await CheckLinesAsync(declaration, lines, day, errors, warnings, cancellationToken).ConfigureAwait(false);

        if (!string.Equals(declaration.DeclarationType, CustomsDeclarationTypes.Transit, StringComparison.Ordinal))
        {
            if (settings is null || string.IsNullOrEmpty(settings.TraderIdentificationNumber))
            {
                errors.Add(new CustomsValidationIssue("settings", "The customs settings of the company lack the declarant."));
            }
            else
            {
                var message = EdecDeclarationXmlBuilder.Build(
                    declaration,
                    lines,
                    settings,
                    await parties.ReadAsync(declaration.ConsignorContactId, cancellationToken).ConfigureAwait(false),
                    await parties.ReadAsync(declaration.ImporterContactId, cancellationToken).ConfigureAwait(false),
                    await parties.ReadAsync(declaration.ConsigneeContactId, cancellationToken).ConfigureAwait(false));
                errors.AddRange(EdecSchemaValidator.Errors(message).Select(m => new CustomsValidationIssue("schema", m)));
            }
        }

        return (errors, [.. warnings.Distinct(StringComparer.Ordinal)]);
    }

    private async Task<HashSet<string>?> ValidCodesAsync(string type, IReadOnlyList<string> used, DateOnly day, CancellationToken cancellationToken)
    {
        if (!await records.AnyAsync(r => r.DataType == type, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var codes = used.ToList();
        var found = await records.ListAsync(
            r => r.DataType == type && codes.Contains(r.Code) && r.IsActive,
            cancellationToken).ConfigureAwait(false);
        return found.Where(r => !(r.ValidFrom > day) && !(r.ValidTo < day)).Select(r => r.Code).ToHashSet(StringComparer.Ordinal);
    }

    private async Task CheckCountriesAsync(CustomsDeclaration declaration, DateOnly day, List<CustomsValidationIssue> errors, CancellationToken cancellationToken)
    {
        (string Field, string? Code)[] countries =
        [
            ("dispatch_country", declaration.DispatchCountry),
            ("destination_country", declaration.DestinationCountry),
            ("transportation_country", declaration.TransportationCountry),
        ];
        var used = countries.Select(c => c.Code).OfType<string>().ToList();
        if (used.Count == 0 || await ValidCodesAsync(CustomsMasterDataTypes.Countries, used, day, cancellationToken).ConfigureAwait(false) is not { } valid)
        {
            return;
        }

        errors.AddRange(countries.Where(c => c.Code is not null && !valid.Contains(c.Code))
            .Select(c => new CustomsValidationIssue(c.Field, $"Country {c.Code} is not in the customs country table.")));
    }

    private async Task CheckLinesAsync(
        CustomsDeclaration declaration,
        IReadOnlyList<CustomsDeclarationItem> lines,
        DateOnly day,
        List<CustomsValidationIssue> errors,
        List<string> warnings,
        CancellationToken cancellationToken)
    {
        if (lines.Count == 0)
        {
            errors.Add(new CustomsValidationIssue("items", "A declaration needs at least one line."));
            return;
        }

        var tariffs = await ValidCodesAsync(CustomsMasterDataTypes.TariffNumbers, [.. lines.Select(l => l.CommodityCode).Distinct(StringComparer.Ordinal)], day, cancellationToken).ConfigureAwait(false);
        var packagings = await ValidCodesAsync(CustomsMasterDataTypes.PackagingTypes, [.. lines.Select(l => l.PackagingType).OfType<string>().Distinct(StringComparer.Ordinal)], day, cancellationToken).ConfigureAwait(false);
        var countries = await ValidCodesAsync(CustomsMasterDataTypes.Countries, [.. lines.Select(l => l.OriginCountry).OfType<string>().Distinct(StringComparer.Ordinal)], day, cancellationToken).ConfigureAwait(false);
        var documentTypes = await ValidCodesAsync(
            CustomsMasterDataTypes.DocumentTypes,
            [.. lines.SelectMany(l => CustomsJson.Read<CustomsProducedDocument>(l.ProducedDocuments)).Select(d => d.DocumentType).OfType<string>().Distinct(StringComparer.Ordinal)],
            day,
            cancellationToken).ConfigureAwait(false);
        const string statisticalType = CustomsMasterDataTypes.StatisticalKeys;
        var tariffCodes = lines.Select(l => l.CommodityCode).Distinct(StringComparer.Ordinal).ToList();
        var hasKeys = await records.AnyAsync(r => r.DataType == statisticalType, cancellationToken).ConfigureAwait(false);
        var keys = (await records.ListAsync(r => r.DataType == statisticalType && r.TariffCode != null && tariffCodes.Contains(r.TariffCode), cancellationToken).ConfigureAwait(false))
            .Select(r => (r.TariffCode, r.Code))
            .ToHashSet();

        foreach (var line in lines)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"items.{line.LineNumber}");
            if (line.GrossMass <= 0)
            {
                errors.Add(new CustomsValidationIssue($"{prefix}.gross_mass", "The gross mass must be positive."));
            }

            if (line.NetMass > line.GrossMass)
            {
                errors.Add(new CustomsValidationIssue($"{prefix}.net_mass", "The net mass cannot exceed the gross mass."));
            }

            if (line.OriginCountry is null && string.Equals(declaration.DeclarationType, CustomsDeclarationTypes.Import, StringComparison.Ordinal))
            {
                errors.Add(new CustomsValidationIssue($"{prefix}.origin_country", "The country of origin is required on an import."));
            }

            CheckCode($"{prefix}.commodity_code", "tariff numbers", line.CommodityCode, tariffs, errors, warnings);
            CheckCode($"{prefix}.packaging_type", "packaging types", line.PackagingType, packagings, errors, warnings);
            CheckCode($"{prefix}.origin_country", "countries", line.OriginCountry, countries, errors, warnings);

            if (line.StatisticalCode is { } key && hasKeys && !keys.Contains((line.CommodityCode, key.ToString(CultureInfo.InvariantCulture))))
            {
                errors.Add(new CustomsValidationIssue(
                    $"{prefix}.statistical_code",
                    string.Create(CultureInfo.InvariantCulture, $"Statistical key {key} does not belong to tariff number {line.CommodityCode}.")));
            }

            if (documentTypes is not null)
            {
                errors.AddRange(CustomsJson.Read<CustomsProducedDocument>(line.ProducedDocuments)
                    .Where(d => !string.IsNullOrEmpty(d.DocumentType) && !documentTypes.Contains(d.DocumentType))
                    .Select(d => new CustomsValidationIssue($"{prefix}.produced_documents", $"Document type {d.DocumentType} is not valid on the declaration date.")));
            }
        }
    }
}
