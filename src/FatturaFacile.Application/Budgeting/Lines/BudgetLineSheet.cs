// <copyright file="BudgetLineSheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>
/// The lines of one version held in memory, so that several writes of the same request see each other before they are
/// saved. A released line is removed by <see cref="RemoveReleased"/> unless it is written again.
/// </summary>
public sealed class BudgetLineSheet
{
    private readonly IRepository<BudgetLine> _repository;
    private readonly Guid _versionId;
    private readonly Dictionary<(BudgetLineKey Key, int Period), BudgetLine> _lines = [];
    private readonly HashSet<BudgetLine> _released = [];
    private readonly List<BudgetLine> _duplicates = [];

    private BudgetLineSheet(IRepository<BudgetLine> repository, Guid versionId)
    {
        _repository = repository;
        _versionId = versionId;
    }

    /// <summary>Loads the lines of a version.</summary>
    /// <param name="repository">The lines.</param>
    /// <param name="versionId">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sheet.</returns>
    public static Task<BudgetLineSheet> LoadAsync(IRepository<BudgetLine> repository, Guid versionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(repository);
        return LoadCoreAsync(repository, versionId, cancellationToken);
    }

    /// <summary>Finds the line of a combination and period.</summary>
    /// <param name="key">The combination.</param>
    /// <param name="period">The period.</param>
    /// <returns>The line, or <see langword="null"/>.</returns>
    public BudgetLine? Find(BudgetLineKey key, int period) => _lines.GetValueOrDefault((key, period));

    /// <summary>Writes the amount of a period of a combination, replacing the line that is there.</summary>
    /// <param name="key">The combination.</param>
    /// <param name="period">The period.</param>
    /// <param name="values">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line.</returns>
    public Task<BudgetLine> WriteAsync(BudgetLineKey key, int period, BudgetLineValues values, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(values);
        return WriteCoreAsync(key, period, values, cancellationToken);
    }

    /// <summary>Marks the lines a driver wrote as to be removed.</summary>
    /// <param name="driverId">The driver.</param>
    public void Release(Guid driverId) => _released.UnionWith(_lines.Values.Concat(_duplicates).Where(l => l.DriverId == driverId));

    /// <summary>Marks every line, to replace the whole content.</summary>
    public void ReleaseAll() => _released.UnionWith(_lines.Values.Concat(_duplicates));

    /// <summary>Deletes the released lines that were not written again.</summary>
    public void RemoveReleased()
    {
        foreach (var line in _released)
        {
            _repository.Remove(line);
        }

        _released.Clear();
    }

    private static async Task<BudgetLineSheet> LoadCoreAsync(IRepository<BudgetLine> repository, Guid versionId, CancellationToken cancellationToken)
    {
        var sheet = new BudgetLineSheet(repository, versionId);
        foreach (var line in await repository.ListAsync(l => l.VersionId == versionId, cancellationToken).ConfigureAwait(false))
        {
            if (!sheet._lines.TryAdd((new BudgetLineKey(line.AccountId, line.CostCenterId, line.ProjectId), line.Period), line))
            {
                sheet._duplicates.Add(line);
            }
        }

        return sheet;
    }

    private async Task<BudgetLine> WriteCoreAsync(BudgetLineKey key, int period, BudgetLineValues values, CancellationToken cancellationToken)
    {
        var current = Find(key, period);
        var line = current ?? new BudgetLine { VersionId = _versionId, AccountId = key.AccountId, CostCenterId = key.CostCenterId, ProjectId = key.ProjectId, Period = period };
        line.Amount = values.Amount;
        line.Source = values.Source;
        line.DriverId = values.DriverId;
        line.Notes = values.Notes;
        line.Quantity = values.Quantity;
        line.UnitPrice = values.UnitPrice;
        _ = _released.Remove(line);
        if (current is null)
        {
            await _repository.AddAsync(line, cancellationToken).ConfigureAwait(false);
            _lines[(key, period)] = line;
        }
        else
        {
            _repository.Update(line);
        }

        return line;
    }
}
