// <copyright file="GetBudgetGridQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>Handles <see cref="GetBudgetGridQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="projects">The projects.</param>
public sealed class GetBudgetGridQueryHandler(
    IRepository<BudgetVersion> versions,
    IRepository<BudgetLine> lines,
    IRepository<LedgerAccount> accounts,
    IRepository<CostCenter> costCenters,
    IProjectLookup projects) : IRequestHandler<GetBudgetGridQuery, BudgetGridDto>
{
    private const int KeyLength = 32;

    /// <inheritdoc/>
    public Task<BudgetGridDto> Handle(GetBudgetGridQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string KeyOf(BudgetLineKey key) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes($"{key.AccountId}|{key.CostCenterId}|{key.ProjectId}")))[..KeyLength];

    private static BudgetGridCellDto CellOf(IReadOnlyCollection<BudgetLine> cell)
    {
        decimal? quantity = cell.Any(l => l.Quantity is not null) ? cell.Sum(l => l.Quantity ?? 0m) : null;
        var price = cell.OrderBy(l => l.Period).LastOrDefault(l => l.UnitPrice is not null)?.UnitPrice;
        return new BudgetGridCellDto(BudgetNumbers.Amount(cell.Sum(l => l.Amount)), BudgetNumbers.Quantity(quantity), BudgetNumbers.Price(price));
    }

    private async Task<BudgetGridDto> HandleCoreAsync(GetBudgetGridQuery request, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(request.VersionId, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        var versionId = version.Id;
        var all = await lines.ListAsync(l => l.VersionId == versionId, cancellationToken).ConfigureAwait(false);
        var slots = BudgetGridSlots.Of(version);
        var size = BudgetPeriods.Count / slots.Count;

        Guid[] accountIds = [.. all.Select(l => l.AccountId).Distinct()];
        Guid[] centerIds = [.. all.Where(l => l.CostCenterId is not null).Select(l => l.CostCenterId!.Value).Distinct()];
        var accountNames = (await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var centerNames = (await costCenters.ListAsync(c => centerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);

        var projectLabels = await projects.LabelsAsync(all.Where(l => l.ProjectId is not null).Select(l => l.ProjectId!.Value), cancellationToken).ConfigureAwait(false);

        var rows = all.GroupBy(l => new BudgetLineKey(l.AccountId, l.CostCenterId, l.ProjectId)).Select(g =>
        {
            var account = accountNames.GetValueOrDefault(g.Key.AccountId);
            var center = g.Key.CostCenterId is { } centerId ? centerNames.GetValueOrDefault(centerId) : null;
            var project = g.Key.ProjectId is { } projectId ? projectLabels.GetValueOrDefault(projectId) : null;
            return new BudgetGridRowDto
            {
                Key = KeyOf(g.Key),
                AccountId = g.Key.AccountId,
                AccountCode = account?.AccountCode,
                AccountName = account?.Name,
                CostCenterId = g.Key.CostCenterId,
                CostCenterCode = center?.Code,
                CostCenterName = center?.Name,
                ProjectId = g.Key.ProjectId,
                ProjectCode = project?.Number,
                ProjectName = project?.Name,
                Cells = g.GroupBy(l => ((l.Period - 1) / size) + 1).OrderBy(c => c.Key).ToDictionary(c => c.Key, c => CellOf([.. c])),
                Total = BudgetNumbers.Amount(g.Sum(l => l.Amount)),
            };
        });

        var totals = new BudgetGridTotalsDto
        {
            Total = BudgetNumbers.Amount(all.Sum(l => l.Amount)),
            Slots = all.GroupBy(l => ((l.Period - 1) / size) + 1).OrderBy(c => c.Key).ToDictionary(c => c.Key, c => BudgetNumbers.Amount(c.Sum(l => l.Amount))),
        };
        return new BudgetGridDto
        {
            VersionId = version.Id,
            Granularity = version.Granularity,
            Slots = slots,
            Rows = [.. rows.OrderBy(r => r.AccountCode + r.CostCenterCode + r.ProjectCode, StringComparer.Ordinal).ThenBy(r => r.Key, StringComparer.Ordinal)],
            Totals = totals,
        };
    }
}
