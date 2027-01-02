// <copyright file="SelfBillingMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>What the screens read.</summary>
public static class SelfBillingMapper
{
    /// <summary>An agreement for the buyer.</summary>
    /// <param name="a">The agreement.</param>
    /// <param name="supplierName">The supplier.</param>
    /// <returns>The view.</returns>
    public static SelfBillingAgreementDto Agreement(SelfBillingAgreement a, string? supplierName)
    {
        ArgumentNullException.ThrowIfNull(a);
        return new SelfBillingAgreementDto(a.Id, a.AgreementNumber, a.SupplierId, supplierName, a.Status, a.FiscalRegime, a.DocumentType, a.SourceType, a.Frequency, a.EffectiveFrom, a.EffectiveTo, new SelfBillingSeriesDto(a.SeriesPrefix, a.SeriesNextNumber, a.SeriesYear, a.SeriesYearlyReset, a.SeriesPadding), a.Currency, a.DocumentLanguage, a.SupplierFiscalRegime, a.DefaultVatRate is { } rate ? SelfBillingMath.Text2(rate) : null, a.DefaultVatNature, a.VatLegalReference, a.PaymentTermsDays, a.PaymentTermsCode, new SelfBillingAcceptanceDto(IsAccepted(a), a.AcceptanceSource, a.AcceptanceSignedOn, a.AcceptanceReference, a.AcceptanceDocumentPath is not null, a.AcceptedAt, a.AcceptedIp, a.AcceptedByLabel), a.CreatedBy, a.SubmittedBy, a.SubmittedAt, a.DecidedBy, a.DecidedAt, a.StatusReason, a.LastPeriodTo, a.NextRunOn, a.LastRunAt, a.Notes, a.CreatedAt, a.UpdatedAt);
    }

    /// <summary>Whether the acceptance of the supplier is on file.</summary>
    /// <param name="a">The agreement.</param>
    /// <returns>Whether it is.</returns>
    public static bool IsAccepted(SelfBillingAgreement a)
    {
        ArgumentNullException.ThrowIfNull(a);
        return a.AcceptanceSignedOn is not null || a.AcceptedAt is not null;
    }

    /// <summary>An agreement for its supplier.</summary>
    /// <param name="a">The agreement.</param>
    /// <returns>The view.</returns>
    public static PortalSelfBillingAgreementDto PortalAgreement(SelfBillingAgreement a)
    {
        ArgumentNullException.ThrowIfNull(a);
        var canAccept = a.AcceptedAt is null && (string.Equals(a.Status, SelfBillingVocabulary.PendingApproval, StringComparison.Ordinal) || string.Equals(a.Status, SelfBillingVocabulary.Active, StringComparison.Ordinal) || string.Equals(a.Status, SelfBillingVocabulary.Suspended, StringComparison.Ordinal));
        return new PortalSelfBillingAgreementDto(a.Id, a.AgreementNumber, a.Status, a.FiscalRegime, a.DocumentType, a.SourceType, a.Frequency, a.EffectiveFrom, a.EffectiveTo, a.Currency, a.DocumentLanguage, a.PaymentTermsDays, a.SeriesPrefix, IsAccepted(a), a.AcceptedAt, a.AcceptanceSignedOn, a.AcceptanceReference, canAccept);
    }

    /// <summary>A billable record.</summary>
    /// <param name="i">The record.</param>
    /// <returns>The view.</returns>
    public static SelfBillingSourceDto Source(SelfBillingSourceItem i)
    {
        ArgumentNullException.ThrowIfNull(i);
        return new SelfBillingSourceDto(i.Kind, i.SourceId, i.HeaderId, i.Reference, i.Description, SelfBillingMath.Text4(i.Quantity), i.Uom, SelfBillingMath.Text4(i.UnitPrice), SelfBillingMath.Text2(i.NetAmount), SelfBillingMath.Text2(i.VatRate), i.VatNature, i.PerformanceDate, i.Currency);
    }

    /// <summary>A run for the buyer.</summary>
    /// <param name="r">The run.</param>
    /// <param name="agreementNumber">The agreement.</param>
    /// <param name="supplierName">The supplier.</param>
    /// <param name="lines">The lines, when read.</param>
    /// <returns>The view.</returns>
    public static SelfBillingRunDto Run(SelfBillingRun r, string? agreementNumber, string? supplierName, IReadOnlyList<SelfBillingRunLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(r);
        var sdi = string.Equals(r.FiscalRegime, SelfBillingVocabulary.Italy, StringComparison.Ordinal)
            ? new SelfBillingSdiDto(r.SdiFileName, r.SdiIdentifier, Shown(r.SdiStatus), r.SdiSentAt, r.SdiOutcomeAt, r.SdiError)
            : null;
        return new SelfBillingRunDto(r.Id, r.AgreementId, agreementNumber, r.SupplierId, supplierName, r.Status, r.Trigger, r.FiscalRegime, r.DocumentType, r.SourceType, r.PeriodFrom, r.PeriodTo, r.Currency, r.DocumentLanguage, r.DocumentNumber, r.DocumentDate, r.LineCount, SelfBillingMath.Text2(r.TotalNet), SelfBillingMath.Text2(r.TotalTax), SelfBillingMath.Text2(r.TotalGross), Vat(r), r.PaymentReference, r.PaymentDueDate, new SelfBillingArtifactsDto(r.XmlPath is not null, r.PdfPath is not null, r.XmlSha256, r.PdfSha256, r.GenerationCount), sdi, r.CreatedBy, r.GeneratedAt, r.GeneratedBy, r.IssuedAt, r.IssuedBy, r.CancelledAt, r.CancelledBy, r.CancelReason, r.CreatedAt, lines is null ? null : [.. lines.OrderBy(l => l.LineNumber).Select(l => new SelfBillingRunLineDto(l.LineNumber, l.SourceKind, l.SourceId, l.SourceReference, l.Description, SelfBillingMath.Text4(l.Quantity), l.Uom, SelfBillingMath.Text4(l.UnitPrice), SelfBillingMath.Text2(l.NetAmount), SelfBillingMath.Text2(l.VatRate), l.VatNature, l.PerformanceDate))]);
    }

    /// <summary>An issued document for its supplier: no internal users, SDI errors or notes.</summary>
    /// <param name="r">The run.</param>
    /// <param name="agreementNumber">The agreement.</param>
    /// <param name="lines">The lines, when read.</param>
    /// <returns>The view.</returns>
    public static PortalSelfBillingDocumentDto PortalDocument(SelfBillingRun r, string? agreementNumber, IReadOnlyList<SelfBillingRunLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(r);
        return new PortalSelfBillingDocumentDto(r.Id, r.AgreementId, agreementNumber, r.FiscalRegime, r.DocumentType, r.DocumentNumber, r.DocumentDate, r.PeriodFrom, r.PeriodTo, r.Currency, r.DocumentLanguage, SelfBillingMath.Text2(r.TotalNet), SelfBillingMath.Text2(r.TotalTax), SelfBillingMath.Text2(r.TotalGross), Vat(r), r.PaymentReference, r.PaymentDueDate, r.IssuedAt, string.Equals(r.FiscalRegime, SelfBillingVocabulary.Italy, StringComparison.Ordinal) ? Shown(r.SdiStatus) : null, new PortalSelfBillingDownloadsDto(r.XmlPath is not null, r.PdfPath is not null), lines is null ? null : [.. lines.OrderBy(l => l.LineNumber).Select(l => new PortalSelfBillingLineDto(l.LineNumber, l.SourceReference, l.Description, SelfBillingMath.Text4(l.Quantity), l.Uom, SelfBillingMath.Text4(l.UnitPrice), SelfBillingMath.Text2(l.NetAmount), SelfBillingMath.Text2(l.VatRate), l.PerformanceDate))]);
    }

    /// <summary>The totals by VAT rate as stored on a run.</summary>
    /// <param name="breakdown">The totals.</param>
    /// <returns>The JSON text.</returns>
    public static string WriteVat(IReadOnlyList<SelfBillingVatDto> breakdown) => JsonSerializer.Serialize(breakdown);

    /// <summary>A history entry.</summary>
    /// <param name="e">The entry.</param>
    /// <returns>The view.</returns>
    public static SelfBillingEventDto Event(SelfBillingEvent e)
    {
        ArgumentNullException.ThrowIfNull(e);
        JsonElement? payload = e.Payload is null ? null : JsonElement.Parse(e.Payload);
        return new SelfBillingEventDto(e.Id, e.Action, e.FromStatus, e.ToStatus, e.ActorId, e.ActorType, payload, e.CreatedAt);
    }

    private static string? Shown(string? sdiStatus) => string.Equals(sdiStatus, "SENDING", StringComparison.Ordinal) ? null : sdiStatus;

    private static IReadOnlyList<SelfBillingVatDto> Vat(SelfBillingRun r) =>
        string.IsNullOrEmpty(r.VatBreakdown) ? [] : JsonSerializer.Deserialize<List<SelfBillingVatDto>>(r.VatBreakdown) ?? [];
}
