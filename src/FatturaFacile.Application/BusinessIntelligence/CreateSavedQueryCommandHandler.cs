// <copyright file="CreateSavedQueryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Saves a query after checking it against the semantic catalog.</summary>
/// <param name="queries">The saved queries.</param>
/// <param name="planner">The planner.</param>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="tenants">The tenant.</param>
public sealed class CreateSavedQueryCommandHandler(
    IRepository<BiSavedQuery> queries,
    BiQueryPlanner planner,
    BiAccess access,
    SavedQueryPresenter presenter,
    ITenantCalendar calendar,
    ITenantProvider tenants)
    : IRequestHandler<CreateSavedQueryCommand, SavedQueryDto>
{
    /// <inheritdoc />
    public Task<SavedQueryDto> Handle(CreateSavedQueryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SavedQueryDto> HandleCoreAsync(CreateSavedQueryCommand request, CancellationToken cancellationToken)
    {
        var plan = await planner
            .BuildAsync(new BiQueryDefinition(request.Dataset!, request.Spec, request.CalculatedMeasures, request.Pivot), cancellationToken)
            .ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var query = new BiSavedQuery
        {
            OwnerId = access.UserId,
            Name = request.Name!.Trim(),
            Description = request.Description,
            Visibility = request.Visibility ?? BiVocabulary.Private,
            SnapshotFrequency = request.SnapshotFrequency,
            NextSnapshotOn = SnapshotSchedule.Next(request.SnapshotFrequency, today),
        };
        SavedQueryContent.Write(query, plan);
        query.AssignTenant(tenants.TenantId);
        await queries.AddAsync(query, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(query, cancellationToken).ConfigureAwait(false);
    }
}
