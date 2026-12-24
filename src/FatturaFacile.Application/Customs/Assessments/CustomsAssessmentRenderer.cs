// <copyright file="CustomsAssessmentRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Documents;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Makes a readable copy of a decision; the signed XML stays the original.</summary>
/// <param name="pdf">The PDF renderer.</param>
/// <param name="tenants">The companies.</param>
public sealed class CustomsAssessmentRenderer(ITabularPdfRenderer pdf, IRepository<Tenant> tenants)
{
    /// <summary>Renders the copy.</summary>
    /// <param name="decision">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF bytes.</returns>
    public Task<byte[]> RenderAsync(CustomsAssessmentDecision decision, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(decision);
        return RenderCoreAsync(decision, cancellationToken);
    }

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private async Task<byte[]> RenderCoreAsync(CustomsAssessmentDecision decision, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(decision.TenantId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<IReadOnlyList<string>> rows =
        [
            ["Document type", decision.DocumentType],
            ["Version", decision.Version.ToString(CultureInfo.InvariantCulture)],
            ["Document date", decision.DocumentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)],
            ["Direction", decision.Direction],
            ["Declaration number", decision.TraderDeclarationNumber ?? "-"],
            ["Duty", Amount(decision.DutyAmount)],
            ["VAT", Amount(decision.VatAmount)],
            ["VAT base", Amount(decision.VatBaseAmount)],
            ["Signature check", decision.SignatureStatus],
            ["XML SHA-256", decision.XmlSha256],
        ];
        var document = new TabularPdfDocument(
            "Assessment decision " + decision.Mrn,
            $"Readable copy made from the archived XML for {tenant?.LegalName}. The signed XML is the original.",
            [string.Empty, string.Empty],
            rows,
            []);
        return await pdf.RenderAsync(document, firstPage: 1, cancellationToken).ConfigureAwait(false);
    }
}
