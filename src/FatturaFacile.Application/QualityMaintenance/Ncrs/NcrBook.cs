// <copyright file="NcrBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Reads and changes the non-conformities of the quality module together with their quality-maintenance details.</summary>
/// <param name="records">The non-conformity book of the quality module.</param>
/// <param name="nonconformities">The non-conformities.</param>
/// <param name="details">The details.</param>
/// <param name="links">The 8D links.</param>
/// <param name="reports">The 8D reports.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="mapper">The mapper.</param>
public sealed class NcrBook(
    NonconformityBook records,
    IRepository<QualityNonconformity> nonconformities,
    IRepository<QmcNcrDetail> details,
    IRepository<QmcEightDNcr> links,
    IRepository<QmcEightDReport> reports,
    IRepository<QmcInspection> inspections,
    IMapper mapper)
{
    /// <summary>Gets the non-conformity book of the quality module.</summary>
    public NonconformityBook Records => records;

    /// <summary>Copies the sent detail fields.</summary>
    /// <param name="detail">The details.</param>
    /// <param name="fields">The sent fields.</param>
    public static void Apply(QmcNcrDetail detail, NcrDetailFields fields)
    {
        ArgumentNullException.ThrowIfNull(detail);
        ArgumentNullException.ThrowIfNull(fields);
        detail.ProductId = fields.ProductId.Or(detail.ProductId);
        detail.LotNumber = fields.LotNumber.Or(detail.LotNumber);
        detail.QuantityAffected = fields.QuantityAffected.Value ?? detail.QuantityAffected;
        detail.QuantityDefective = fields.QuantityDefective.Value ?? detail.QuantityDefective;
        detail.DefectCode = fields.DefectCode.Or(detail.DefectCode);
        detail.ContainmentDisposition = fields.ContainmentDisposition.Or(detail.ContainmentDisposition);
        detail.EstimatedCost = fields.EstimatedCost.Value ?? detail.EstimatedCost;
        detail.ActualCost = fields.ActualCost.Value ?? detail.ActualCost;
        detail.DueDate = fields.DueDate.Or(detail.DueDate);
    }

    /// <summary>Loads a non-conformity that can still be changed.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The non-conformity.</returns>
    public Task<QualityNonconformity> RequireOpenAsync(Guid id, CancellationToken cancellationToken) => records.RequireOpenAsync(id, cancellationToken);

    /// <summary>Gets the details of a non-conformity, adding them when it has none.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The tracked details and whether they are new.</returns>
    public Task<(QmcNcrDetail Detail, bool IsNew)> DetailOfAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return DetailCoreAsync(record, cancellationToken);
    }

    /// <summary>Adds new details or marks the existing ones as changed.</summary>
    /// <param name="detail">The details.</param>
    /// <param name="isNew">Whether they are new.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task SaveAsync(QmcNcrDetail detail, bool isNew, CancellationToken cancellationToken) =>
        isNew ? details.AddAsync(detail, cancellationToken) : UpdateAsync(detail);

    /// <summary>Moves an open non-conformity under investigation.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task StartInvestigationAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return string.Equals(record.Status, QualityVocabulary.Open, StringComparison.Ordinal)
            ? records.Journal.MoveAsync(record, QualityVocabulary.Investigating, "QMS_NONCONFORMITY_INVESTIGATING", notes: null, cancellationToken)
            : Task.CompletedTask;
    }

    /// <summary>Changes the extended status, moving the non-conformity along when needed.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="detail">The details.</param>
    /// <param name="status">The wanted extended status.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">When the status does not fit.</exception>
    public Task ApplyExtendedStatusAsync(QualityNonconformity record, QmcNcrDetail detail, string status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(detail);
        if (string.Equals(status, QmcVocabulary.Draft, StringComparison.Ordinal) && !string.Equals(record.Status, QualityVocabulary.Open, StringComparison.Ordinal))
        {
            throw QmcErrors.NcrDraftOnlyOpen(record.Status);
        }

        if (string.Equals(status, QualityVocabulary.Verification, StringComparison.Ordinal)
            && !string.Equals(record.Status, QualityVocabulary.CapaInProgress, StringComparison.Ordinal)
            && !string.Equals(record.Status, QualityVocabulary.Verification, StringComparison.Ordinal))
        {
            throw QmcErrors.NcrVerificationNeedsCapa(record.Status);
        }

        detail.ExtendedStatus = status;
        return string.Equals(status, QmcVocabulary.UnderInvestigation, StringComparison.Ordinal) || string.Equals(status, QmcVocabulary.ContainmentApplied, StringComparison.Ordinal)
            ? StartInvestigationAsync(record, cancellationToken)
            : Task.CompletedTask;
    }

    /// <summary>Describes a non-conformity with its details.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="detail">The details, if any.</param>
    /// <param name="today">The current date.</param>
    /// <returns>The description without actions and reports.</returns>
    public QmcNcrDto Summarize(QualityNonconformity record, QmcNcrDetail? detail, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(record);
        var dto = mapper.Map<QmcNcrDto>(record) with
        {
            EffectiveStatus = NcrStatusRules.Effective(record.Status, detail?.ExtendedStatus),
            ProductId = detail?.ProductId,
            LotNumber = detail?.LotNumber,
        };
        return detail is null
            ? dto
            : dto with
            {
                ExtendedStatus = detail.ExtendedStatus,
                QuantityAffected = detail.QuantityAffected,
                QuantityDefective = detail.QuantityDefective,
                DefectCode = detail.DefectCode,
                ContainmentDisposition = detail.ContainmentDisposition,
                ContainmentAppliedAt = detail.ContainmentAppliedAt,
                EstimatedCost = detail.EstimatedCost,
                ActualCost = detail.ActualCost,
                DueDate = detail.DueDate,
                IsOverdue = detail.DueDate < today && QualityVocabulary.OpenStatuses.Contains(record.Status, StringComparer.Ordinal),
                InspectionId = detail.InspectionId,
            };
    }

    /// <summary>Reads a non-conformity with its details, CAPA actions and 8D reports.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public async Task<QmcNcrDto> DescribeAsync(Guid id, CancellationToken cancellationToken)
    {
        var record = await nonconformities.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? await records.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var detail = (await details.ListAsync(x => x.NcrId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var actions = await records.ActionsAsync(id, cancellationToken).ConfigureAwait(false);
        var reportIds = (await links.ListAsync(x => x.NcrId == id, cancellationToken).ConfigureAwait(false)).Select(x => x.EightDId).ToList();
        var found = await reports.ListAsync(x => reportIds.Contains(x.Id), cancellationToken).ConfigureAwait(false);
        var inspection = detail?.InspectionId is { } inspectionId ? await inspections.GetByIdAsync(inspectionId, cancellationToken).ConfigureAwait(false) : null;
        return Summarize(record, detail, today) with
        {
            InspectionNumber = inspection?.Number,
            CapaActions = [.. actions.Select(x => records.Describe(x, today))],
            EightDReports = [.. found.OrderBy(x => x.Number, StringComparer.Ordinal).Select(mapper.Map<QmcEightDRefDto>)],
        };
    }

    private Task UpdateAsync(QmcNcrDetail detail)
    {
        details.Update(detail);
        return Task.CompletedTask;
    }

    private async Task<(QmcNcrDetail Detail, bool IsNew)> DetailCoreAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        var found = (await details.ListAsync(x => x.NcrId == record.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return found is null
            ? (new QmcNcrDetail { NcrId = record.Id, ExtendedStatus = NcrStatusRules.Effective(record.Status, extended: null) }, true)
            : (found, false);
    }
}
