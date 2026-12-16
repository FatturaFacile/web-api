// <copyright file="CopyBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Handles <see cref="CopyBudgetVersionCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CopyBudgetVersionCommandHandler(IRepository<BudgetVersion> versions, IRepository<BudgetLine> lines, IRepository<BudgetDriver> drivers, BudgetVersionPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<CopyBudgetVersionCommand, BudgetVersionDto>
{
    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(CopyBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static BudgetVersion DraftOf(BudgetVersion source, CopyBudgetVersionCommand request) => new()
    {
        Name = request.Name.Value!,
        Description = request.Description.Value ?? source.Description,
        FiscalYear = source.FiscalYear,
        YearStart = source.YearStart,
        VersionType = request.VersionType.Value ?? BudgetVersionTypes.Forecast,
        Currency = source.Currency,
        Granularity = source.Granularity,
        BaseVersionId = source.Id,
        SeasonalWeightsJson = source.SeasonalWeightsJson,
    };

    private async Task<BudgetVersionDto> HandleCoreAsync(CopyBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        var source = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        var copy = DraftOf(source, request);
        await BudgetVersionRules.EnsureNameIsFreeAsync(versions, copy, cancellationToken).ConfigureAwait(false);
        await versions.AddAsync(copy, cancellationToken).ConfigureAwait(false);
        var driverMap = await CopyDriversAsync(source.Id, copy.Id, cancellationToken).ConfigureAwait(false);
        await CopyLinesAsync(source.Id, copy.Id, driverMap, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.OneAsync(copy, withApprovals: false, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Dictionary<Guid, Guid>> CopyDriversAsync(Guid sourceId, Guid copyId, CancellationToken cancellationToken)
    {
        var map = new Dictionary<Guid, Guid>();
        foreach (var driver in await drivers.ListAsync(d => d.VersionId == sourceId, cancellationToken).ConfigureAwait(false))
        {
            var clone = new BudgetDriver
            {
                VersionId = copyId,
                Name = driver.Name,
                AccountId = driver.AccountId,
                CostCenterId = driver.CostCenterId,
                ProjectId = driver.ProjectId,
                Quantity = driver.Quantity,
                Rate = driver.Rate,
                SpreadMethod = driver.SpreadMethod,
                PercentagesJson = driver.PercentagesJson,
                StartPeriod = driver.StartPeriod,
                EndPeriod = driver.EndPeriod,
                IsActive = driver.IsActive,
            };
            await drivers.AddAsync(clone, cancellationToken).ConfigureAwait(false);
            map[driver.Id] = clone.Id;
        }

        return map;
    }

    private async Task CopyLinesAsync(Guid sourceId, Guid copyId, Dictionary<Guid, Guid> driverMap, CancellationToken cancellationToken)
    {
        foreach (var line in await lines.ListAsync(l => l.VersionId == sourceId, cancellationToken).ConfigureAwait(false))
        {
            var clone = new BudgetLine
            {
                VersionId = copyId,
                AccountId = line.AccountId,
                CostCenterId = line.CostCenterId,
                ProjectId = line.ProjectId,
                Period = line.Period,
                Amount = line.Amount,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                Source = line.Source,
                DriverId = line.DriverId is { } driverId && driverMap.TryGetValue(driverId, out var mapped) ? mapped : null,
                Notes = line.Notes,
            };
            await lines.AddAsync(clone, cancellationToken).ConfigureAwait(false);
        }
    }
}
