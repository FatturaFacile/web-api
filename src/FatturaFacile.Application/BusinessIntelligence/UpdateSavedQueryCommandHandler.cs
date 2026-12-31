// <copyright file="UpdateSavedQueryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Changes a saved query.</summary>
/// <param name="queries">The saved queries.</param>
/// <param name="shares">The shares.</param>
/// <param name="planner">The planner.</param>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class UpdateSavedQueryCommandHandler(
    IRepository<BiSavedQuery> queries,
    IRepository<BiShare> shares,
    BiQueryPlanner planner,
    BiAccess access,
    SavedQueryPresenter presenter,
    ITenantCalendar calendar)
    : IRequestHandler<UpdateSavedQueryCommand, SavedQueryDto>
{
    /// <inheritdoc />
    public Task<SavedQueryDto> Handle(UpdateSavedQueryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SavedQueryDto> HandleCoreAsync(UpdateSavedQueryCommand request, CancellationToken cancellationToken)
    {
        var query = await queries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SavedQueryNotFound();
        await access.RequireEditAsync(query, BiVocabulary.SavedQueryResource, cancellationToken).ConfigureAwait(false);
        await ApplyContentAsync(query, request, cancellationToken).ConfigureAwait(false);
        if (request.Name.HasValue)
        {
            query.Name = request.Name.Value!.Trim();
        }

        if (request.Description.HasValue)
        {
            query.Description = request.Description.Value;
        }

        if (request.SnapshotFrequency.HasValue
            && !string.Equals(request.SnapshotFrequency.Value, query.SnapshotFrequency, StringComparison.Ordinal))
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            query.SnapshotFrequency = request.SnapshotFrequency.Value;
            query.NextSnapshotOn = SnapshotSchedule.Next(query.SnapshotFrequency, today);
        }

        if (request.Visibility.HasValue)
        {
            var id = query.Id;
            var isShared = !string.Equals(request.Visibility.Value, BiVocabulary.Company, StringComparison.Ordinal)
                && await shares.AnyAsync(s => s.ResourceType == BiVocabulary.SavedQueryResource && s.ResourceId == id, cancellationToken).ConfigureAwait(false);
            query.Visibility = isShared ? BiVocabulary.Shared : request.Visibility.Value!;
        }

        queries.Update(query);
        return await presenter.PresentAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The query is checked again as a whole whenever any part of it changes.</summary>
    /// <param name="query">The saved query.</param>
    /// <param name="request">The changes.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    private async Task ApplyContentAsync(BiSavedQuery query, UpdateSavedQueryCommand request, CancellationToken cancellationToken)
    {
        bool[] sent = [request.Dataset.HasValue, request.Spec.HasValue, request.CalculatedMeasures.HasValue, request.Pivot.HasValue];
        if (!Array.Exists(sent, s => s))
        {
            return;
        }

        var stored = SavedQueryContent.Read(query);
        var merged = new BiQueryDefinition(
            request.Dataset.HasValue ? request.Dataset.Value! : stored.Dataset,
            request.Spec.HasValue ? request.Spec.Value : stored.Spec,
            request.CalculatedMeasures.HasValue ? request.CalculatedMeasures.Value : stored.CalculatedMeasures,
            request.Pivot.HasValue ? request.Pivot.Value : stored.Pivot);
        SavedQueryContent.Write(query, await planner.BuildAsync(merged, cancellationToken).ConfigureAwait(false));
    }
}
