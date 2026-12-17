// <copyright file="NcrBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Loads, describes and records the NCRs.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="journal">The history and audit trail.</param>
/// <param name="mapper">The mapper.</param>
public sealed class NcrBook(IRepository<QualityNonconformity> records, NonconformityJournal journal, IMapper mapper)
{
    /// <summary>Sets the cost components that were sent and, when any was, the total.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="costs">The sent costs.</param>
    public static void ApplyCosts(QualityNonconformity record, NcrCostFields costs)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(costs);
        var any = false;
        record.ScrapCost = Pick(costs.ScrapCost, record.ScrapCost, ref any);
        record.ReworkLaborCost = Pick(costs.ReworkLaborCost, record.ReworkLaborCost, ref any);
        record.ReworkMaterialCost = Pick(costs.ReworkMaterialCost, record.ReworkMaterialCost, ref any);
        record.AdminCost = Pick(costs.AdminCost, record.AdminCost, ref any);
        record.ReturnCost = Pick(costs.ReturnCost, record.ReturnCost, ref any);
        if (any)
        {
            Total(record);
        }
    }

    /// <summary>Sets the total cost of poor quality from the components.</summary>
    /// <param name="record">The non-conformity.</param>
    public static void Total(QualityNonconformity record)
    {
        ArgumentNullException.ThrowIfNull(record);
        record.NonQualityCost = record.ScrapCost + record.ReworkLaborCost + record.ReworkMaterialCost + record.AdminCost + record.ReturnCost;
    }

    /// <summary>Loads an NCR.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The non-conformity.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<QualityNonconformity> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await records.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.NotFound();

    /// <summary>Loads an NCR that is neither closed nor cancelled.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The non-conformity.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">It is closed or cancelled.</exception>
    public async Task<QualityNonconformity> RequireOpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var record = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return QualityVocabulary.OpenStatuses.Contains(record.Status, StringComparer.Ordinal) ? record : throw QualityErrors.Locked(record.Status);
    }

    /// <summary>Describes an NCR.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <returns>The NCR.</returns>
    public NcrDto Describe(QualityNonconformity record) => mapper.Map<NcrDto>(record);

    /// <summary>Saves a change of an NCR with its history and audit entry.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="name">The event.</param>
    /// <param name="action">The audited action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(QualityNonconformity record, string name, string action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return RecordCoreAsync(record, name, action, cancellationToken);
    }

    private static decimal Pick(Optional<decimal?> value, decimal current, ref bool any)
    {
        if (value.Value is not { } amount)
        {
            return current;
        }

        any = true;
        return amount;
    }

    private async Task RecordCoreAsync(QualityNonconformity record, string name, string action, CancellationToken cancellationToken)
    {
        records.Update(record);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["number"] = record.Number,
            ["disposition"] = record.Disposition,
            ["total_copq"] = record.NonQualityCost?.ToString(CultureInfo.InvariantCulture),
        };
        await journal.LogAsync(record, name, details, from: null, to: null, cancellationToken).ConfigureAwait(false);
        await journal.AuditAsync(action, record, details, cancellationToken).ConfigureAwait(false);
    }
}
