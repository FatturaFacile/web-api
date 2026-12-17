// <copyright file="RecordConditionReadingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.QualityMaintenance.Assets;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Handles <see cref="RecordConditionReadingsCommand"/>.</summary>
/// <param name="book">The rule book.</param>
/// <param name="rules">The rules.</param>
/// <param name="readings">The readings.</param>
/// <param name="raiser">The opener of predictive work orders.</param>
/// <param name="plants">The plant asset book.</param>
/// <param name="plantStatus">The status keeper of the plants.</param>
/// <param name="described">The reading book.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordConditionReadingsCommandHandler(
    ConditionRuleBook book,
    IRepository<QmcConditionRule> rules,
    IRepository<QmcConditionReading> readings,
    ConditionWorkOrderRaiser raiser,
    PlantAssetBook plants,
    PlantStatusRefresher plantStatus,
    ConditionReadingBook described,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordConditionReadingsCommand, IReadOnlyList<ConditionReadingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ConditionReadingDto>> Handle(RecordConditionReadingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ConditionReadingDto>> HandleCoreAsync(RecordConditionReadingsCommand request, CancellationToken cancellationToken)
    {
        var stored = new List<QmcConditionReading>(request.Readings.Count);
        foreach (var input in request.Readings)
        {
            stored.Add(await RecordAsync(input, cancellationToken).ConfigureAwait(false));
        }

        return await described.DescribeAsync([.. stored.OrderBy(x => x.ReadAt)], cancellationToken).ConfigureAwait(false);
    }

    private async Task<QmcConditionReading> RecordAsync(ConditionReadingInput input, CancellationToken cancellationToken)
    {
        var rule = await book.RequireAsync(input.RuleId!.Value, cancellationToken).ConfigureAwait(false);
        if (!rule.IsActive)
        {
            throw QmcErrors.RuleInactive();
        }

        var value = input.Value!.Value;
        var reading = new QmcConditionReading
        {
            AssetId = rule.AssetId,
            RuleId = rule.Id,
            Value = value,
            ReadAt = input.ReadAt ?? clock.UtcNow,
            Status = QmcConditionEvaluator.Evaluate(value, rule.Direction, rule.WarningThreshold, rule.CriticalThreshold),
            Source = string.IsNullOrWhiteSpace(input.Source) ? "manual" : input.Source,
        };
        if (string.Equals(reading.Status, QmcConditionEvaluator.Critical, StringComparison.Ordinal))
        {
            var order = await raiser.OpenAsync(rule, value, cancellationToken).ConfigureAwait(false);
            if (order is not null)
            {
                reading.WorkOrderId = order.Id;
                rules.Update(rule);
            }
        }

        await readings.AddAsync(reading, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await RefreshPlantAsync(reading, cancellationToken).ConfigureAwait(false);
        return reading;
    }

    /// <summary>An alarm only degrades an operational asset and a normal value only lifts a degraded one; other statuses belong to the work orders or the user.</summary>
    /// <param name="reading">The stored reading.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    private async Task RefreshPlantAsync(QmcConditionReading reading, CancellationToken cancellationToken)
    {
        var (profile, _) = await plants.ProfileAsync(reading.AssetId, cancellationToken).ConfigureAwait(false);
        var expected = string.Equals(reading.Status, QmcConditionEvaluator.Normal, StringComparison.Ordinal) ? "degraded" : QmcPlantVocabulary.DefaultOperationalStatus;
        if (string.Equals(profile.OperationalStatus, expected, StringComparison.Ordinal))
        {
            await plantStatus.RefreshAsync(reading.AssetId, cancellationToken).ConfigureAwait(false);
        }
    }
}
