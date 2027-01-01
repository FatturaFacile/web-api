// <copyright file="VendorRatingHints.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What a supplier can do about its rating (Laravel "VendorRatingFeedbackService").</summary>
/// <param name="documents">The documents.</param>
/// <param name="requirements">The requirements.</param>
/// <param name="translator">The texts.</param>
public sealed class VendorRatingHints(
    IRepository<SupplierDocumentSubmission> documents,
    IRepository<SupplierDocumentRequirement> requirements,
    ITranslator translator)
{
    private const decimal TipBelow = 85m;
    private const int ExpiringWithinDays = 60;

    /// <summary>The hints of a rating.</summary>
    /// <param name="snapshot">The rating.</param>
    /// <param name="today">Today.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hints.</returns>
    public Task<IReadOnlyList<VendorRatingHintDto>> BuildAsync(VendorRatingSnapshot snapshot, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return BuildCoreAsync(snapshot, today, cancellationToken);
    }

    private static decimal? Number(string? value) => value is null ? null : decimal.Parse(value, CultureInfo.InvariantCulture);

    private static Dictionary<string, string?> Values(params (string Key, string? Value)[] values) =>
        values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);

    private static string Fallback(string code) => code switch
    {
        "WEAKEST_KPI" => "The KPI that costs you the most points is \":kpi\" (:value out of 100, :points_lost points lost).",
        "TIP_DELIVERY" => "Deliver the promised quantity by the promised date, and confirm dates and quantities on the order.",
        "TIP_QUALITY" => "Reduce rejected goods and non-conformity reports: check the goods before shipping.",
        "TIP_PRICE" => "Invoice at the ordered unit price and keep your price list up to date.",
        "TIP_COMPLIANCE" => "Upload the missing or expired documents and keep them valid.",
        "COMPLIANCE_BLOCKED" => "Your dossier is blocked: the mandatory document \":document\" is :reason.",
        "DOCUMENT_EXPIRING" => "The document \":document\" expires on :date (in :days days): upload the renewal.",
        _ => "No action needed: keep up the good work.",
    };

    private async Task<string> TextAsync(string key, string fallback, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<VendorRatingHintDto> HintAsync(string code, string? kpi, string severity, Dictionary<string, string?> values, CancellationToken cancellationToken)
    {
        var shown = values.ToDictionary(v => v.Key, v => (object?)v.Value, StringComparer.Ordinal);
        if (kpi is not null && values.ContainsKey("kpi"))
        {
            shown["kpi"] = await TextAsync("vendor_rating.kpis." + kpi, kpi, parameters: null, cancellationToken).ConfigureAwait(false);
        }

        if (values.TryGetValue("reason", out var reason) && reason is not null)
        {
            shown["reason"] = await TextAsync("vendor_rating.reasons." + reason, reason, parameters: null, cancellationToken).ConfigureAwait(false);
        }

        var message = await TextAsync("vendor_rating.hints." + code, Fallback(code), shown, cancellationToken).ConfigureAwait(false);
        foreach (var pair in shown.OrderByDescending(p => p.Key.Length))
        {
            message = message.Replace(":" + pair.Key, Convert.ToString(pair.Value, CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        return new(code, kpi, severity, values, message);
    }

    private async Task<IReadOnlyList<VendorRatingHintDto>> BuildCoreAsync(VendorRatingSnapshot snapshot, DateOnly today, CancellationToken cancellationToken)
    {
        var kpis = VendorRatingMapping.Kpis(snapshot);
        List<VendorRatingHintDto> hints = [];
        var costly = kpis
            .Select(k => (Kpi: k, Lost: Number(k.Value) is { } value && Number(k.EffectiveWeight) is { } weight ? VendorRatingMath.Round((100m - value) * weight / 100m) : 0m))
            .Where(k => k.Lost > 0m)
            .OrderByDescending(k => k.Lost)
            .FirstOrDefault();
        if (costly.Kpi is { } worst)
        {
            hints.Add(await HintAsync("WEAKEST_KPI", worst.Key, "high", Values(("kpi", worst.Key), ("value", worst.Value), ("points_lost", VendorRatingMath.Text(costly.Lost))), cancellationToken).ConfigureAwait(false));
        }

        foreach (var kpi in kpis.Where(k => Number(k.Value) < TipBelow))
        {
            hints.Add(await HintAsync("TIP_" + kpi.Key.ToUpperInvariant(), kpi.Key, "medium", Values(("kpi", kpi.Key), ("value", kpi.Value)), cancellationToken).ConfigureAwait(false));
        }

        foreach (var issue in VendorRatingMapping.Blocking(snapshot))
        {
            hints.Add(await HintAsync("COMPLIANCE_BLOCKED", VendorRatingVocabulary.Compliance, "critical", Values(("document", issue.Code), ("reason", issue.Reason)), cancellationToken).ConfigureAwait(false));
        }

        var supplierId = snapshot.SupplierId;
        var until = today.AddDays(ExpiringWithinDays);
        var expiring = await documents.ListAsync(
            d => d.SupplierId == supplierId && d.Status == SupplierPortalVocabulary.Accepted && d.ExpiresAt != null && d.ExpiresAt >= today && d.ExpiresAt <= until,
            cancellationToken).ConfigureAwait(false);
        var ids = expiring.Select(d => d.RequirementId).ToList();
        var names = ids.Count == 0
            ? []
            : (await requirements.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id, r => r.Name);
        foreach (var document in expiring.OrderBy(d => d.ExpiresAt).Take(10))
        {
            var expires = document.ExpiresAt!.Value;
            hints.Add(await HintAsync(
                "DOCUMENT_EXPIRING",
                VendorRatingVocabulary.Compliance,
                "medium",
                Values(("document", names.GetValueOrDefault(document.RequirementId, string.Empty)), ("days", (expires.DayNumber - today.DayNumber).ToString(CultureInfo.InvariantCulture)), ("date", expires.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))),
                cancellationToken).ConfigureAwait(false));
        }

        if (hints.Count == 0)
        {
            hints.Add(await HintAsync("KEEP_UP", kpi: null, "info", Values(), cancellationToken).ConfigureAwait(false));
        }

        return hints;
    }
}
