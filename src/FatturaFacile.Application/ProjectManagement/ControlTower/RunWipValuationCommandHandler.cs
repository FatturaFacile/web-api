// <copyright file="RunWipValuationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>
/// Handles <see cref="RunWipValuationCommand"/>: the cost variance, schedule variance and indices from the figures sent and
/// the actual cost of the commitments; the estimate at completion is the sum of the manual estimates when there are any, else the
/// revised budget divided by the CPI; the CFO red alert is raised when it exceeds the contracted revenue.
/// </summary>
/// <param name="book">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="budgets">The baseline budgets.</param>
/// <param name="lines">The baseline cost lines.</param>
/// <param name="commitments">The cost commitments.</param>
/// <param name="valuations">The valuations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunWipValuationCommandHandler(
    ProjectBook book,
    PrjAccess access,
    IRepository<PrjBaselineBudget> budgets,
    IRepository<PrjBaselineWbsCostLine> lines,
    IRepository<PrjCostCommitment> commitments,
    IRepository<PrjWipValuation> valuations,
    IUnitOfWork unitOfWork) : IRequestHandler<RunWipValuationCommand, WipValuationDto>
{
    /// <inheritdoc/>
    public Task<WipValuationDto> Handle(RunWipValuationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Payload(WipResult result)
    {
        var payload = new Dictionary<string, object?>(result.TaxSchedule, StringComparer.Ordinal)
        {
            ["journal_lines"] = result.JournalLines.Select(l => new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["account_code"] = l.AccountCode,
                ["account_name"] = l.AccountName,
                ["debit"] = l.Debit,
                ["credit"] = l.Credit,
                ["description"] = l.Description,
            }).ToList(),
        };
        return JsonSerializer.Serialize(payload);
    }

    private async Task<WipValuationDto> HandleCoreAsync(RunWipValuationCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var pv = request.PvBcws.Value!.Value;
        var ev = request.EvBcwp.Value!.Value;
        var asOf = request.AsOfDate.Value!.Value;
        var budget = (await budgets.ListAsync(b => b.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).OrderByDescending(b => b.VersionNumber).FirstOrDefault();
        var revenue = budget?.ContractedRevenueAmount ?? 0m;
        var method = budget?.WipMethod ?? PrjLedgerVocabulary.PocCostToCost;
        var found = budget is null ? [] : await lines.ListAsync(l => l.BaselineBudgetId == budget.Id, cancellationToken).ConfigureAwait(false);
        var bac = found.Sum(l => l.RevisedBudget);
        var manual = found.Where(l => l.ManualEtcOverride is not null).ToList();
        var ac = (await commitments.ListAsync(c => c.ProjectId == project.Id, cancellationToken).ConfigureAwait(false)).Sum(c => c.ActualInvoicedOrLaborAmount);
        var cpi = ac > 0m ? FinancialEvm.Round(ev / ac) : 1m;
        var spi = pv > 0m ? FinancialEvm.Round(ev / pv) : 1m;
        decimal eac;
        decimal etc;
        if (manual.Count > 0)
        {
            etc = FinancialEvm.Round(manual.Sum(l => l.ManualEtcOverride!.Value));
            eac = FinancialEvm.Round(ac + etc);
        }
        else
        {
            eac = cpi > 0m && bac > 0m ? FinancialEvm.Round(bac / cpi) : ac;
            etc = FinancialEvm.Round(Math.Max(0m, eac - ac));
        }

        var result = WipValuation.Calculate(
            request.CountryCode.Value!,
            new WipInput(method, revenue, ac, eac, request.BilledToDate.Value ?? 0m, request.IsUltraAnnual.Value ?? true, asOf.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        var valuation = new PrjWipValuation
        {
            ProjectId = project.Id,
            AsOfDate = asOf,
            PvBcws = FinancialEvm.Round(pv),
            EvBcwp = FinancialEvm.Round(ev),
            AcAcwp = FinancialEvm.Round(ac),
            Cv = FinancialEvm.Round(ev - ac),
            Sv = FinancialEvm.Round(ev - pv),
            Cpi = cpi,
            Spi = spi,
            Etc = etc,
            Eac = FinancialEvm.Round(eac),
            PocPct = result.PocPct,
            AccruedWipAssetAmount = result.AccruedWipAsset,
            DeferredRevenueLiabilityAmount = result.DeferredRevenueLiability,
            OnerousContractLossProvisionAmount = result.OnerousLossProvision,
            StandardApplied = result.Standard,
            TaxSchedulePayload = Payload(result),
            CfoRedAlertTriggered = revenue > 0m && eac > revenue,
        };
        valuation.AssignCompany(project.CompanyId);
        await valuations.AddAsync(valuation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return WipValuationDto.From(valuation);
    }
}
