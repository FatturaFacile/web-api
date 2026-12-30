// <copyright file="RunDueSnapshotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>
/// Handles <see cref="RunDueSnapshotCommand"/>. The next due day moves forward first, so that a crash does not repeat
/// the run; the figures are those the owner would get (tenant, companies, branches and module access).
/// </summary>
/// <param name="queries">The saved queries.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="actingUser">The user the run acts for.</param>
/// <param name="context">The tenant context resolver.</param>
/// <param name="gate">The module access.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="taker">The snapshot taker.</param>
/// <param name="failures">The failure texts.</param>
public sealed class RunDueSnapshotCommandHandler(
    IRepository<BiSavedQuery> queries,
    IRepository<BiSnapshot> snapshots,
    IUnitOfWork unitOfWork,
    IActingUser actingUser,
    ITenantContextResolver context,
    IModuleAccessGate gate,
    ITenantProvider tenants,
    ITenantCalendar calendar,
    SnapshotTaker taker,
    BiFailureText failures)
    : IRequestHandler<RunDueSnapshotCommand, bool>
{
    private const string Module = "business_intelligence";

    /// <inheritdoc/>
    public Task<bool> Handle(RunDueSnapshotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var query = await queries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (query is not { SnapshotFrequency: { } frequency, NextSnapshotOn: { } due } || due > today)
        {
            return false;
        }

        query.NextSnapshotOn = SnapshotSchedule.Next(frequency, today);
        queries.Update(query);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var snapshot = await TakeAsync(query, today, cancellationToken).ConfigureAwait(false);
        await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task<BiSnapshot> TakeAsync(BiSavedQuery query, DateOnly today, CancellationToken cancellationToken)
    {
        using var acting = actingUser.ActAs(query.OwnerId);
        try
        {
            var tenantId = tenants.TenantId!.Value;
            var owner = query.OwnerId.ToString("D");
            _ = await context
                .ResolveAsync(
                    new TenantContextRequest { UserId = query.OwnerId, Method = "GET", RequestedTenantId = tenantId.ToString("D"), DeclaredUserId = owner },
                    cancellationToken)
                .ConfigureAwait(false);
            var allowed = await gate.AllowsAsync(query.OwnerId, tenantId, Module, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false);
            return allowed
                ? await taker.TakeAsync(query, BiVocabulary.Scheduled, query.OwnerId, today, cancellationToken).ConfigureAwait(false)
                : throw BiErrors.AccessDenied();
        }
        catch (DomainException failure)
        {
            var snapshot = taker.Start(query, BiVocabulary.Scheduled, query.OwnerId, today);
            snapshot.Status = BiVocabulary.Failed;
            snapshot.Error = await failures.ForAsync(failure, cancellationToken).ConfigureAwait(false);
            return snapshot;
        }
    }
}
