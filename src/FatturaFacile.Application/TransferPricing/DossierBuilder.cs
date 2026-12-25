// <copyright file="DossierBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>
/// Builds the content of a benefit test dossier from the runs it documents: the Italian national documentation and the Swiss
/// ESTV dossier, with the risk of the 35% withholding tax.
/// </summary>
/// <param name="records">The agreements, runs, lines and invoices.</param>
/// <param name="studies">The benchmark studies.</param>
/// <param name="tenants">The entities.</param>
/// <param name="companies">The companies of the active entity.</param>
/// <param name="capitals">The invested capital of the responsibility centers.</param>
public sealed class DossierBuilder(
    RunInvoicingRepositories records,
    CorridorStudies studies,
    IRepository<Tenant> tenants,
    IRepository<Company> companies,
    InvestedCapitalReader capitals)
{
    private const int WithholdingRate = 35;

    /// <summary>Builds the content.</summary>
    /// <param name="runs">The documented runs; the first one gives the currency.</param>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content.</returns>
    public Task<DossierContent> BuildAsync(IReadOnlyList<TransferPricingRun> runs, int fiscalYear, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(runs);
        return BuildCoreAsync(runs, fiscalYear, cancellationToken);
    }

    private static string SourceType(TransferPricingRunLine line)
    {
        if (line.BenefitTestEvidenceJson is not { Length: > 0 } json)
        {
            return string.Empty;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.ValueKind == JsonValueKind.Object
            && document.RootElement.TryGetProperty("source_type", out var type)
                ? type.GetString() ?? string.Empty
                : string.Empty;
    }

    private static DossierDelivery Delivery(TransferPricingAgreement agreement, IReadOnlyList<TransferPricingRunLine> lines)
    {
        var ledger = lines.Where(l => string.Equals(l.SourceReferenceType, TransferPricingRunVocabulary.LedgerSource, StringComparison.Ordinal)).ToList();
        var figures = RunFigures.Of(lines);
        return new DossierDelivery(
            agreement.Id,
            agreement.ContractCode,
            ledger.Select(l => l.SourceReferenceId).Distinct(StringComparer.Ordinal).Count(),
            [.. ledger.Select(SourceType).Where(t => t.Length > 0).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)],
            lines.Min(l => l.PostingDate),
            lines.Max(l => l.PostingDate),
            RunAmounts.Format(figures.Excluded + figures.PassThrough + figures.Eligible));
    }

    private static DossierIndicator Position(TransferPricingAgreement agreement, RunFigures figures, BenchmarkCorridor? study, string indicator, decimal capital)
    {
        var value = CorridorEvaluator.Indicator(indicator, figures.Markup, figures.Eligible, figures.PassThrough, capital);
        var placed = study is null || value is null
            ? CorridorEvaluator.NoBenchmark
            : CorridorEvaluator.Status(value.Value, study.Q1Value, study.Q3Value, CorridorEvaluator.DefaultBufferPct);
        var status = value is null ? CorridorEvaluator.NoData : placed;

        return new DossierIndicator(agreement.Id, agreement.ContractCode, indicator, value, study?.Q1Value, study?.MedianValue, study?.Q3Value, status);
    }

    private static bool IsOutside(string status) =>
        string.Equals(status, CorridorEvaluator.Below, StringComparison.Ordinal) || string.Equals(status, CorridorEvaluator.Above, StringComparison.Ordinal);

    private static string ReasonOf(string status) =>
        string.Equals(status, CorridorEvaluator.Below, StringComparison.Ordinal) ? "out_of_range_below_q1" : "out_of_range_above_q3";

    private static IReadOnlyList<BenefitCheckDto> Checklist(TransferPricingAgreement agreement) =>
        agreement.BenefitTestChecklist is { Count: > 0 } checklist
            ? [.. checklist.Select(c => new BenefitCheckDto(c.Key, c.Checked, c.EvidenceNote))]
            : [.. TransferPricingVocabulary.BenefitChecklist.Select(key => new BenefitCheckDto(key, Checked: false, EvidenceNote: null))];

    private async Task<DossierContent> BuildCoreAsync(IReadOnlyList<TransferPricingRun> runs, int fiscalYear, CancellationToken cancellationToken)
    {
        var runIds = runs.Select(r => r.Id).ToList();
        var agreementIds = runs.SelectMany(r => r.AgreementIds ?? []).Distinct().ToList();
        var agreements = (await records.Agreements.ListAsync(a => agreementIds.Contains(a.Id), cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.ContractCode, StringComparer.Ordinal).ToList();
        var lines = await records.Lines.ListAsync(l => runIds.Contains(l.RunId), cancellationToken).ConfigureAwait(false);
        var library = await studies.ActiveAsync(cancellationToken).ConfigureAwait(false);
        var capital = await capitals.ByAgreementAsync(agreements, cancellationToken).ConfigureAwait(false);
        var duplicated = await OtherChargesAsync(runIds, agreementIds, lines, cancellationToken).ConfigureAwait(false);
        var currency = runs[0].Currency;

        var transactions = new List<DossierTransaction>();
        var reconciliation = new List<DossierReconciliation>();
        var indicators = new List<DossierIndicator>();
        var defense = new List<DossierDefense>();
        var benefit = new List<DossierBenefitTest>();
        var delivery = new List<DossierDelivery>();
        var duplicates = new List<DossierDuplicate>();
        var contracts = new List<DossierContract>();
        var reasons = new List<string>();
        var atRisk = 0m;

        void Risk(decimal amount, string reason)
        {
            atRisk += amount;
            if (!reasons.Contains(reason, StringComparer.Ordinal))
            {
                reasons.Add(reason);
            }
        }

        foreach (var agreement in agreements)
        {
            var own = lines.Where(l => l.AgreementId == agreement.Id).ToList();
            var figures = RunFigures.Of(own);
            var markup = RunAmounts.Format(agreement.MarkupPercentage);
            var total = RunAmounts.Format(figures.Excluded + figures.PassThrough + figures.Eligible);
            transactions.Add(new DossierTransaction(
                agreement.Id, agreement.ContractCode, agreement.Title, agreement.ServiceCategory, agreement.TpMethod, agreement.JurisdictionAxis, markup, RunAmounts.Format(figures.Recharge), currency));
            reconciliation.Add(new DossierReconciliation(
                agreement.Id,
                agreement.ContractCode,
                total,
                RunAmounts.Format(figures.Excluded),
                RunAmounts.Format(figures.PassThrough),
                RunAmounts.Format(figures.Eligible),
                RunAmounts.Format(figures.Markup),
                RunAmounts.Format(figures.Recharge),
                agreement.AllocationDriver,
                own.Count > 0 ? own[0].DriverSharePct : 0m));

            var indicator = CorridorStudies.PrimaryIndicator(agreement);
            var study = CorridorStudies.Match(library, agreement, indicator, fiscalYear);
            var position = Position(agreement, figures, study, indicator, capital[agreement.Id]);
            indicators.Add(position);
            defense.Add(new DossierDefense(
                agreement.Id, agreement.ContractCode, indicator, position.Value, position.Q1, position.Median, position.Q3, position.Status, markup));
            benefit.Add(new DossierBenefitTest(
                agreement.Id, agreement.ContractCode, agreement.BenefitTestDescription, agreement.BenefitTestVerified, Checklist(agreement)));
            delivery.Add(Delivery(agreement, own));
            contracts.Add(new DossierContract(
                agreement.Id, agreement.ContractCode, agreement.Title, agreement.ContractAttachmentPath is not null, agreement.ContractAttachmentPath));

            if (!agreement.BenefitTestVerified)
            {
                Risk(figures.Recharge, "benefit_test_not_verified");
            }

            if (study is not null && IsOutside(position.Status))
            {
                var required = CorridorEvaluator.MarkupForTarget(indicator, study.MedianValue, figures.Eligible, figures.PassThrough, capital[agreement.Id]);
                Risk(Math.Abs(required - figures.Markup), ReasonOf(position.Status));
            }

            var twice = duplicated.Where(d => d.Line.AgreementId == agreement.Id).ToList();
            if (twice.Count > 0)
            {
                duplicates.AddRange(twice.Select(d => new DossierDuplicate(agreement.Id, agreement.ContractCode, d.Line.SourceReferenceId!, d.RunCode)));
                Risk(twice.Sum(d => d.Line.AllocatedBaseAmount), "duplicate_service");
            }
        }

        var italian = new DossierItalianFile(
            await StructureAsync(agreements, cancellationToken).ConfigureAwait(false), transactions, reconciliation, indicators);
        var swiss = new DossierSwissFile(
            benefit,
            delivery,
            duplicates,
            defense,
            new DossierWithholdingRisk(
                WithholdingRate,
                RunAmounts.Format(atRisk),
                RunAmounts.Format(Math.Round(atRisk * WithholdingRate / 100m, 2, MidpointRounding.AwayFromZero)),
                currency,
                reasons));
        return new DossierContent(italian, swiss, await EvidenceAsync(runs, agreements, contracts, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>The costs of the documented lines that another approved regular run recharged to the same agreement.</summary>
    /// <param name="runIds">The documented runs.</param>
    /// <param name="agreementIds">The agreements.</param>
    /// <param name="documented">The documented lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    private async Task<IReadOnlyList<(TransferPricingRunLine Line, string RunCode)>> OtherChargesAsync(
        List<Guid> runIds,
        List<Guid> agreementIds,
        IReadOnlyList<TransferPricingRunLine> documented,
        CancellationToken cancellationToken)
    {
        var own = documented
            .Where(l => l.SourceReferenceId is not null && string.Equals(l.SourceReferenceType, TransferPricingRunVocabulary.LedgerSource, StringComparison.Ordinal))
            .Select(l => (l.AgreementId, l.SourceReferenceId))
            .ToHashSet();
        if (own.Count == 0)
        {
            return [];
        }

        var others = (await records.Runs.ListAsync(
            r => !runIds.Contains(r.Id)
                && r.RunType == TransferPricingRunVocabulary.Regular
                && (r.Status == TransferPricingRunVocabulary.Approved || r.Status == TransferPricingRunVocabulary.Invoiced),
            cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id, r => r.RunCode);
        if (others.Count == 0)
        {
            return [];
        }

        var otherIds = others.Keys.ToList();
        var sources = own.Select(o => o.SourceReferenceId).Distinct(StringComparer.Ordinal).ToList();
        var rows = await records.Lines.ListAsync(
            l => otherIds.Contains(l.RunId) && agreementIds.Contains(l.AgreementId) && sources.Contains(l.SourceReferenceId),
            cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(l => own.Contains((l.AgreementId, l.SourceReferenceId))).Select(l => (l, others[l.RunId]))];
    }

    private async Task<IReadOnlyList<DossierEntity>> StructureAsync(IReadOnlyList<TransferPricingAgreement> agreements, CancellationToken cancellationToken)
    {
        var parties = agreements
            .Select(a => (Role: "provider", TenantId: a.ProviderTenantId, CompanyId: a.ProviderCompanyId))
            .Concat(agreements.Select(a => (Role: "recipient", TenantId: a.RecipientTenantId, CompanyId: a.RecipientCompanyId)))
            .DistinctBy(p => (p.Role, p.TenantId))
            .ToList();
        var tenantIds = parties.Select(p => p.TenantId).Distinct().ToList();
        var entities = (await tenants.ListAsync(t => tenantIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);

        // Only the companies of the active entity are readable; the others are described by their entity.
        var own = (await companies.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return
        [
            .. parties.Select(p =>
            {
                var tenant = entities.GetValueOrDefault(p.TenantId);
                var company = p.CompanyId is { } id ? own.GetValueOrDefault(id) : null;
                return new DossierEntity(
                    p.Role,
                    p.TenantId,
                    company?.LegalName ?? tenant?.LegalName ?? tenant?.Name ?? p.TenantId.ToString(),
                    company?.Country ?? tenant?.Country,
                    company?.Currency ?? tenant?.DefaultCurrency,
                    company?.VatNumber ?? tenant?.VatNumber);
            }),
        ];
    }

    private async Task<DossierEvidence> EvidenceAsync(
        IReadOnlyList<TransferPricingRun> runs,
        IReadOnlyList<TransferPricingAgreement> agreements,
        IReadOnlyList<DossierContract> contracts,
        CancellationToken cancellationToken)
    {
        var runIds = runs.Select(r => r.Id).ToList();
        var invoices = await records.RunInvoices.ListAsync(i => runIds.Contains(i.RunId), cancellationToken).ConfigureAwait(false);
        var codes = agreements.ToDictionary(a => a.Id, a => a.ContractCode);
        return new DossierEvidence(
            [
                .. invoices.OrderBy(i => i.ActiveInvoiceNumber, StringComparer.Ordinal).ThenBy(i => i.AgreementId)
                    .Select(i => new DossierInvoiceRow(
                        i.RunId,
                        i.AgreementId,
                        codes.GetValueOrDefault(i.AgreementId, string.Empty),
                        i.RecipientTenantId,
                        i.ActiveInvoiceNumber,
                        RunAmounts.Format(i.NetAmount),
                        i.Currency,
                        i.Status)),
            ],
            contracts,
            [.. runs.Select(r => new DossierRunSummary(r.RunCode, r.RunType, r.PeriodStart, r.PeriodEnd))]);
    }
}
