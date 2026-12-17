// <copyright file="CertificateRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Quality.Certificates;

/// <summary>Renders the EN 10204 certificate of an inspection in a language.</summary>
/// <param name="translator">The translator.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="products">The products.</param>
/// <param name="users">The users.</param>
/// <param name="planBook">The control plan book.</param>
public sealed class CertificateRenderer(
    ITranslator translator,
    IRepository<Tenant> tenants,
    ITenantProvider tenant,
    IRepository<CatalogProduct> products,
    IUserDirectory users,
    ControlPlanBook planBook)
{
    private static readonly Dictionary<string, string> English = new(StringComparer.Ordinal)
    {
        ["title_21"] = "Declaration of compliance with the order",
        ["title_31"] = "Inspection certificate",
        ["number"] = "Number",
        ["date"] = "Date",
        ["company"] = "Company",
        ["inspection"] = "Inspection",
        ["product"] = "Product",
        ["lot"] = "Lot",
        ["quantity"] = "Quantity",
        ["source"] = "Source document",
        ["statement_21"] = "We declare that the products supplied comply with the requirements of the order.",
        ["statement_31"] = "We declare that the products supplied comply with the requirements of the order, with the test results below.",
        ["results"] = "Test results",
        ["pass"] = "Pass",
        ["fail"] = "Fail",
        ["concession"] = "Concession",
        ["inspector"] = "Inspector",
        ["signature"] = "Signature",
    };

    /// <summary>Renders the certificate.</summary>
    /// <param name="certificate">The certificate being issued.</param>
    /// <param name="inspection">The inspection.</param>
    /// <param name="measurements">The measurements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF bytes.</returns>
    public Task<byte[]> RenderAsync(
        QualityCertificate certificate,
        QualityInspection inspection,
        IReadOnlyList<QualityInspectionMeasurement> measurements,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        ArgumentNullException.ThrowIfNull(inspection);
        ArgumentNullException.ThrowIfNull(measurements);
        return RenderCoreAsync(certificate, inspection, measurements, cancellationToken);
    }

    private static string Text(decimal? value) => value?.ToString("0.#####", CultureInfo.InvariantCulture) ?? "-";

    private async Task<byte[]> RenderCoreAsync(
        QualityCertificate certificate,
        QualityInspection inspection,
        IReadOnlyList<QualityInspectionMeasurement> measurements,
        CancellationToken cancellationToken)
    {
        var locale = LocaleCode.ResolveBestMatch(certificate.Locale) ?? LocaleCode.Default;
        var extended = string.Equals(certificate.CertificateType, "3.1", StringComparison.Ordinal);

        async Task<string> Label(string key) =>
            await translator.TranslateAsync("quality.certificate." + key, locale, parameters: null, cancellationToken).ConfigureAwait(false)
            ?? English[key];

        var company = tenant.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var product = inspection.ProductId is { } productId ? await products.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false) : null;
        var inspector = inspection.InspectorId is { } userId ? await users.FindAsync(userId, cancellationToken).ConfigureAwait(false) : null;

        List<string> lines =
        [
            $"EN 10204 {certificate.CertificateType} - {await Label("number").ConfigureAwait(false)} {certificate.Number} - {await Label("date").ConfigureAwait(false)} {certificate.GeneratedAt.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}",
            string.Empty,
            $"{await Label("company").ConfigureAwait(false)}: {company?.Name}",
            $"{await Label("inspection").ConfigureAwait(false)}: {inspection.Number}",
            $"{await Label("product").ConfigureAwait(false)}: {product?.Sku} {product?.Name}".TrimEnd(),
            $"{await Label("lot").ConfigureAwait(false)}: {inspection.LotCode ?? "-"}",
            $"{await Label("quantity").ConfigureAwait(false)}: {Text(inspection.LotQuantity)}",
            $"{await Label("source").ConfigureAwait(false)}: {inspection.SourceReference ?? "-"}",
            string.Empty,
            await Label(extended ? "statement_31" : "statement_21").ConfigureAwait(false),
        ];

        if (extended)
        {
            lines.Add(string.Empty);
            lines.Add(await Label("results").ConfigureAwait(false));
            var pass = await Label("pass").ConfigureAwait(false);
            var fail = await Label("fail").ConfigureAwait(false);
            foreach (var parameter in await planBook.ParametersAsync(inspection.ControlPlanId, cancellationToken).ConfigureAwait(false))
            {
                var taken = measurements.Where(m => m.ParameterId == parameter.Id).ToList();
                var values = taken.Where(m => m.MeasuredValue is not null).Select(m => m.MeasuredValue!.Value).ToList();
                var outcome = taken.Exists(m => m.Passed == false) ? fail : pass;
                var figures = values.Count == 0
                    ? string.Empty
                    : $" | {Text(parameter.LowerLimit)} / {Text(parameter.NominalValue)} / {Text(parameter.UpperLimit)} {parameter.Unit} | min {Text(values.Min())}, x {Text(Math.Round(values.Average(), 5, MidpointRounding.AwayFromZero))}, max {Text(values.Max())}";
                lines.Add($"{parameter.Name} (n={taken.Count.ToString(CultureInfo.InvariantCulture)}){figures} | {outcome}");
            }
        }

        if (string.Equals(inspection.Result, QualityInspectionVocabulary.ConditionalPass, StringComparison.Ordinal))
        {
            lines.Add(string.Empty);
            lines.Add($"{await Label("concession").ConfigureAwait(false)}: {inspection.ConcessionNotes}");
        }

        lines.Add(string.Empty);
        lines.Add($"{await Label("inspector").ConfigureAwait(false)}: {inspector?.Name ?? "-"}");
        lines.Add(string.Empty);
        lines.Add($"{await Label("signature").ConfigureAwait(false)}: ______________________________");
        return SimplePdfWriter.Write(await Label(extended ? "title_31" : "title_21").ConfigureAwait(false), lines);
    }
}
