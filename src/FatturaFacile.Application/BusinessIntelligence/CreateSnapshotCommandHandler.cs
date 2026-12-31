// <copyright file="CreateSnapshotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="CreateSnapshotCommand"/>.</summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="resources">The sources.</param>
/// <param name="access">The access rules.</param>
/// <param name="taker">The snapshot taker.</param>
/// <param name="guard">The guard of the figures.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateSnapshotCommandHandler(
    IRepository<BiSnapshot> snapshots,
    BiResources resources,
    BiAccess access,
    SnapshotTaker taker,
    SnapshotGuard guard,
    ITenantCalendar calendar,
    IMapper mapper)
    : IRequestHandler<CreateSnapshotCommand, SnapshotDto>
{
    /// <inheritdoc/>
    public Task<SnapshotDto> Handle(CreateSnapshotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SnapshotDto> HandleCoreAsync(CreateSnapshotCommand request, CancellationToken cancellationToken)
    {
        var type = request.SourceType!;
        var resource = await resources.GetAsync(type, request.SourceId!.Value, cancellationToken).ConfigureAwait(false);
        _ = await access.RequireViewAsync(resource, type, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var snapshot = await taker.TakeAsync(resource, BiVocabulary.Manual, access.UserId, today, cancellationToken).ConfigureAwait(false);
        await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
        var payload = await guard.ReadAsync(snapshot, cancellationToken).ConfigureAwait(false);
        return mapper.Map<SnapshotDto>(snapshot) with { Payload = payload };
    }
}
