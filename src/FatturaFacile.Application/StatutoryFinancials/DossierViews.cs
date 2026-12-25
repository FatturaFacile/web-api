// <copyright file="DossierViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Builds the answers about dossiers.</summary>
/// <param name="years">The fiscal years.</param>
/// <param name="notes">The notes.</param>
/// <param name="translator">The dictionary.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="deposits">The deposit packages.</param>
public sealed class DossierViews(
    IRepository<FiscalYear> years,
    IRepository<StatutoryNotes> notes,
    Abstractions.ITranslator translator,
    IMapper mapper,
    DepositPackages deposits)
{
    /// <summary>Shows dossiers in a list.</summary>
    /// <param name="dossiers">The dossiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<DossierSummaryDto>> SummariesAsync(IReadOnlyList<StatutoryDossier> dossiers, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossiers);
        return SummariesCoreAsync(dossiers, cancellationToken);
    }

    /// <summary>Shows a dossier in a list.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row.</returns>
    public async Task<DossierSummaryDto> SummaryAsync(StatutoryDossier dossier, CancellationToken cancellationToken) =>
        (await SummariesAsync([dossier], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Shows a dossier with everything generated, labelled in its language.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detail.</returns>
    public Task<DossierDetailDto> DetailAsync(StatutoryDossier dossier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return DetailCoreAsync(dossier, cancellationToken);
    }

    private static JsonNode? Parse(string? json) => string.IsNullOrWhiteSpace(json) ? null : JsonNode.Parse(json);

    private static JsonNode? HiddenReserves(StatutoryDossier dossier)
    {
        if (Parse(dossier.HiddenReservesJson) is not JsonObject config)
        {
            return null;
        }

        config["result"] = Parse(dossier.HiddenReservesResultJson);
        return config;
    }

    private static List<StatutoryLineDto> Label(IReadOnlyList<StatutoryLineDto> lines, StatutoryTexts texts) =>
        [.. lines.Select(l => l with { Label = texts.Line(l.Code) })];

    private static QuadratureDto? Quadrature(StoredQuadrature? stored) => stored is null
        ? null
        : new QuadratureDto
        {
            Scale = stored.Scale,
            RoundingReserve = SfMoney.Text(stored.RoundingReserve),
            RoundingIncome = SfMoney.Text(stored.RoundingIncome),
            RoundingCost = SfMoney.Text(stored.RoundingCost),
            BalanceSheetResidual = SfMoney.Text(stored.BalanceSheetResidual),
            IncomeStatementResidual = SfMoney.Text(stored.IncomeStatementResidual),
            ReserveLineCode = stored.Codes.BsReserve,
            IncomeLineCode = stored.Codes.IsRoundIncome,
            CostLineCode = stored.Codes.IsRoundCost,
        };

    private static ReclassificationDto? Reclassification(ReclassificationReport? report, StatutoryTexts texts) => report is null
        ? null
        : new ReclassificationDto
        {
            Bifront = [.. report.Bifront.Select(b => b with { LineLabel = texts.Line(b.Line) })],
            Unmapped = [.. report.Unmapped.Select(u => u with { LineLabel = u.Line is null ? null : texts.Line(u.Line) })],
            Warnings = [.. report.Warnings.Select(w => w with { Message = texts.Render(w.Code, w.Params).Body })],
        };

    private async Task<IReadOnlyList<DossierSummaryDto>> SummariesCoreAsync(IReadOnlyList<StatutoryDossier> dossiers, CancellationToken cancellationToken)
    {
        var ids = dossiers.Select(d => d.FiscalYearId).Distinct().ToList();
        var found = (await years.ListAsync(y => ids.Contains(y.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(y => y.Id);
        return
        [
            .. dossiers.Select(d => mapper.Map<DossierSummaryDto>(d) with
            {
                FiscalYear = found.TryGetValue(d.FiscalYearId, out var year) ? mapper.Map<FiscalYearRefDto>(year) : null,
            }),
        ];
    }

    private async Task<DossierDetailDto> DetailCoreAsync(StatutoryDossier dossier, CancellationToken cancellationToken)
    {
        var summary = await SummaryAsync(dossier, cancellationToken).ConfigureAwait(false);
        var texts = await StatutoryTexts.LoadAsync(translator, dossier.Locale, cancellationToken).ConfigureAwait(false);
        var balance = StatutoryJson.Read<BalanceSheetStatementDto>(dossier.BalanceSheetJson);
        var income = StatutoryJson.Read<IncomeStatementStatementDto>(dossier.IncomeStatementJson);
        var cash = StatutoryJson.Read<CashFlowStatementDto>(dossier.CashFlowJson);
        var workspace = (await notes.ListAsync(n => n.DossierId == dossier.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var package = await deposits.FindAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        var documents = await deposits.ArtifactsAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        return new DossierDetailDto(summary)
        {
            ShareCapital = dossier.ShareCapital is { } capital ? SfMoney.Text(capital) : null,
            Options = Parse(dossier.OptionsJson),
            Statements = new StatementsDto(
                balance is null ? null : balance with { Lines = Label(balance.Lines, texts) },
                income is null ? null : income with { Lines = Label(income.Lines, texts) },
                cash is null ? null : cash with { Lines = Label(cash.Lines, texts) }),
            Quadrature = Quadrature(StatutoryJson.Read<StoredQuadrature>(dossier.QuadratureJson)),
            Reclassification = Reclassification(StatutoryJson.Read<ReclassificationReport>(dossier.ReclassificationJson), texts),
            Eligibility = StatutoryJson.Read<EligibilityDto>(dossier.EligibilityJson),
            ProfitAllocationProposal = StatutoryJson.Read<ProfitAllocationDto>(dossier.ProfitAllocationJson),
            HiddenReservesConfig = HiddenReserves(dossier),
            CashFlowStatement = cash is null ? null : new CashFlowSummaryDto(cash.Method, cash.Reconciled, cash.StandardLabel),
            Notes = workspace is null ? null : NotesViews.ToDto(workspace),
            Package = DepositPackages.View(dossier, package),
            Artifacts = documents,
            FilingReference = dossier.FilingReference,
        };
    }
}
