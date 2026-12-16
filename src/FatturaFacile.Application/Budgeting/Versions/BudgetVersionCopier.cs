// <copyright file="BudgetVersionCopier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Creates draft versions from a source version; the caller saves them.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="drivers">The drivers.</param>
public sealed class BudgetVersionCopier(IRepository<BudgetVersion> versions, IRepository<BudgetLine> lines, IRepository<BudgetDriver> drivers)
{
    /// <summary>Prepares a draft with the fiscal year, currency, granularity and weights of the source.</summary>
    /// <param name="source">The source.</param>
    /// <param name="name">The name.</param>
    /// <param name="description">The description, or <see langword="null"/> to keep the one of the source.</param>
    /// <param name="versionType">The type.</param>
    /// <returns>The draft, not yet added.</returns>
    public static BudgetVersion DraftOf(BudgetVersion source, string name, string? description, string versionType)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new BudgetVersion
        {
            Name = name,
            Description = description ?? source.Description,
            FiscalYear = source.FiscalYear,
            YearStart = source.YearStart,
            VersionType = versionType,
            Currency = source.Currency,
            Granularity = source.Granularity,
            BaseVersionId = source.Id,
            SeasonalWeightsJson = source.SeasonalWeightsJson,
        };
    }

    /// <summary>Adds a version without content, when its name is free.</summary>
    /// <param name="version">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task AddAsync(BudgetVersion version, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(version);
        return AddCoreAsync(version, cancellationToken);
    }

    /// <summary>Adds a draft with the drivers and lines of the source, when its name is free.</summary>
    /// <param name="source">The source.</param>
    /// <param name="draft">The draft.</param>
    /// <param name="scale">The factor applied to the amounts of the lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task CopyAsync(BudgetVersion source, BudgetVersion draft, decimal scale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(draft);
        return CopyCoreAsync(source, draft, scale, cancellationToken);
    }

    private async Task AddCoreAsync(BudgetVersion version, CancellationToken cancellationToken)
    {
        await BudgetVersionRules.EnsureNameIsFreeAsync(versions, version, cancellationToken).ConfigureAwait(false);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
    }

    private async Task CopyCoreAsync(BudgetVersion source, BudgetVersion draft, decimal scale, CancellationToken cancellationToken)
    {
        await AddCoreAsync(draft, cancellationToken).ConfigureAwait(false);
        var driverMap = await CopyDriversAsync(source.Id, draft.Id, cancellationToken).ConfigureAwait(false);
        var sourceId = source.Id;
        foreach (var line in await lines.ListAsync(l => l.VersionId == sourceId, cancellationToken).ConfigureAwait(false))
        {
            var clone = new BudgetLine
            {
                VersionId = draft.Id,
                AccountId = line.AccountId,
                CostCenterId = line.CostCenterId,
                ProjectId = line.ProjectId,
                Period = line.Period,
                Amount = Math.Round(line.Amount * scale, 2, MidpointRounding.AwayFromZero),
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                Source = line.Source,
                DriverId = line.DriverId is { } driverId && driverMap.TryGetValue(driverId, out var mapped) ? mapped : null,
                Notes = line.Notes,
            };
            await lines.AddAsync(clone, cancellationToken).ConfigureAwait(false);
        }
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
}
