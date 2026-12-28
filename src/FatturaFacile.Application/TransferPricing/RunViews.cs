// <copyright file="RunViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Builds the views of the runs.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="lines">The run lines.</param>
/// <param name="invoices">The run invoices.</param>
/// <param name="directory">The directory of the entities.</param>
/// <param name="texts">The invoice wording.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RunViews(
    IRepository<TransferPricingAgreement> agreements,
    IRepository<TransferPricingRunLine> lines,
    IRepository<TransferPricingRunInvoice> invoices,
    ConsolidationTenantDirectory directory,
    RunTexts texts,
    DossierStore dossiers,
    IMapper mapper)
{
    /// <summary>Builds the detail of a run from its stored lines.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<RunDetailDto> DetailAsync(TransferPricingRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return DetailCoreAsync(run, cancellationToken);
    }

    /// <summary>Builds the view of a simulation.</summary>
    /// <param name="context">The run.</param>
    /// <param name="allocation">The allocation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<RunPreviewDto> PreviewAsync(RunContext context, RunAllocation allocation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(allocation);
        return PreviewCoreAsync(context, allocation, cancellationToken);
    }

    private static IReadOnlyList<RunWaterfallStepDto> Waterfall(decimal raw, RunFigures figures) =>
    [
        new("total_raw_costs", RunAmounts.Format(raw)),
        new("excluded_shareholder_costs", RunAmounts.Format(figures.Excluded)),
        new("passthrough_costs", RunAmounts.Format(figures.PassThrough)),
        new("eligible_cost_base", RunAmounts.Format(figures.Eligible)),
        new("applied_markup_amount", RunAmounts.Format(figures.Markup)),
        new("total_recharge_amount", RunAmounts.Format(figures.Recharge)),
    ];

    private static IReadOnlyList<RunCostSourceDto> Sources(IEnumerable<TransferPricingRunLine> rows) =>
    [
        .. rows.GroupBy(l => l.SourceReferenceId, StringComparer.Ordinal).Select(g => g.First())
            .OrderBy(l => l.PostingDate).ThenBy(l => l.SourceReferenceId, StringComparer.Ordinal)
            .Select(l => new RunCostSourceDto
            {
                SourceReferenceId = l.SourceReferenceId,
                SourceDescription = l.SourceDescription,
                PostingDate = l.PostingDate,
                AccountCode = l.AccountCode,
                CostCenterId = l.CostCenterId,
                Classification = l.CostClassification,
                OriginalClassification = l.OriginalClassification,
                OverrideNote = l.OverrideNote,
                RawAmount = RunAmounts.Format(l.RawAmount),
            }),
    ];

    private static RunByAgreementDto Share(TransferPricingAgreement agreement, RunFigures figures, decimal sharePct, IReadOnlyDictionary<Guid, string> names) => new()
    {
        AgreementId = agreement.Id,
        ContractCode = agreement.ContractCode,
        Title = agreement.Title,
        RecipientTenantId = agreement.RecipientTenantId,
        RecipientName = names.GetValueOrDefault(agreement.RecipientTenantId),
        SharePct = sharePct,
        MarkupPct = agreement.MarkupPercentage,
        Excluded = RunAmounts.Format(figures.Excluded),
        Passthrough = RunAmounts.Format(figures.PassThrough),
        Eligible = RunAmounts.Format(figures.Eligible),
        Markup = RunAmounts.Format(figures.Markup),
        Recharge = RunAmounts.Format(figures.Recharge),
    };

    private async Task<RunDetailDto> DetailCoreAsync(TransferPricingRun run, CancellationToken cancellationToken)
    {
        var runId = run.Id;
        Guid[] ids = [.. run.AgreementIds ?? []];
        var rows = await lines.ListAsync(l => l.RunId == runId, cancellationToken).ConfigureAwait(false);
        var scope = (await agreements.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.ContractCode, StringComparer.Ordinal).ToList();
        var documents = await invoices.ListAsync(i => i.RunId == runId, cancellationToken).ConfigureAwait(false);
        var names = await directory.NamesAsync([.. scope.Select(a => a.RecipientTenantId).Concat(documents.Select(d => d.RecipientTenantId)).Distinct()], cancellationToken).ConfigureAwait(false);
        var figures = new RunFigures(run.ExcludedShareholderCosts, run.PassthroughCosts, run.EligibleCostBase, run.AppliedMarkupAmount);
        var dossier = await dossiers.FindForRunAsync(runId, cancellationToken).ConfigureAwait(false);
        return mapper.Map<RunDetailDto>(run) with
        {
            Dossier = dossier is null ? null : await dossiers.ViewAsync(dossier, cancellationToken).ConfigureAwait(false),
            ByAgreement =
            [
                .. scope.Select(a =>
                {
                    var own = rows.Where(l => l.AgreementId == a.Id).ToList();
                    return Share(a, RunFigures.Of(own), own.Count > 0 ? own[0].DriverSharePct : 0m, names);
                }),
            ],
            Waterfall = Waterfall(run.TotalRawCosts, figures),
            CostSources = Sources(rows),
            Invoices =
            [
                .. documents.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id)
                    .Select(d => mapper.Map<RunInvoiceDto>(d) with { RecipientName = names.GetValueOrDefault(d.RecipientTenantId) }),
            ],
        };
    }

    private async Task<RunPreviewDto> PreviewCoreAsync(RunContext context, RunAllocation allocation, CancellationToken cancellationToken)
    {
        var names = await directory.NamesAsync([.. context.Agreements.Select(a => a.RecipientTenantId).Distinct()], cancellationToken).ConfigureAwait(false);
        var sum = allocation.Weights.Values.Sum();
        var shares = new List<RunByAgreementDto>();
        var documents = new List<RunInvoicePreviewDto>();
        foreach (var agreement in context.Agreements)
        {
            var figures = RunFigures.Of(allocation.Lines.Where(l => l.AgreementId == agreement.Id));
            var share = sum > 0m ? Math.Round(allocation.Weights[agreement.Id] / sum * 100m, 6, MidpointRounding.AwayFromZero) : 0m;
            shares.Add(Share(agreement, figures, share, names));
            var items = await texts.ItemsAsync(agreement, figures, cancellationToken).ConfigureAwait(false);
            documents.Add(new RunInvoicePreviewDto(agreement.Id, names.GetValueOrDefault(agreement.RecipientTenantId), RunAmounts.Format(figures.Recharge), context.Currency, items));
        }

        var total = RunFigures.Of(allocation.Lines);
        var header = new RunPreviewHeaderDto
        {
            PeriodStart = context.From,
            PeriodEnd = context.To,
            PeriodKind = context.PeriodKind,
            Currency = context.Currency,
            ExchangeRate = context.ExchangeRate,
            TotalRawCosts = RunAmounts.Format(allocation.TotalRaw),
            ExcludedShareholderCosts = RunAmounts.Format(total.Excluded),
            PassthroughCosts = RunAmounts.Format(total.PassThrough),
            EligibleCostBase = RunAmounts.Format(total.Eligible),
            AppliedMarkupAmount = RunAmounts.Format(total.Markup),
            TotalRechargeAmount = RunAmounts.Format(total.Recharge),
        };
        return new RunPreviewDto(header, Waterfall(allocation.TotalRaw, total), shares, documents, Sources(allocation.Lines));
    }
}
