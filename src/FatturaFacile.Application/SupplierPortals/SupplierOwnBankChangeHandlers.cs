// <copyright file="SupplierOwnBankChangeHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The bank detail changes of the signed-in supplier: its own only, with the IBAN hidden.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="store">The tables.</param>
/// <param name="desk">The rules.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="announcer">The notices to the supplier.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SupplierOwnBankChangeHandlers(
    SupplierPortalSessions sessions,
    SupplierBankChangeStore store,
    SupplierBankChangeDesk desk,
    SupplierActivityRecorder activity,
    SupplierBankChangeAnnouncer announcer,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListOwnBankChangesQuery, IReadOnlyList<OwnBankChangeDto>>,
      IRequestHandler<RequestOwnBankChangeCommand, OwnBankChangeDto>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OwnBankChangeDto>> Handle(ListOwnBankChangesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OwnBankChangeDto> Handle(RequestOwnBankChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RequestAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<OwnBankChangeDto>> ListAsync(ListOwnBankChangesQuery request, CancellationToken cancellationToken)
    {
        var supplierId = (await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false)).Supplier.Id;
        var rows = await store.Changes.ListAsync(c => c.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id).Select(SupplierBankChangeDesk.ToOwnDto)];
    }

    private async Task<OwnBankChangeDto> RequestAsync(RequestOwnBankChangeCommand request, CancellationToken cancellationToken)
    {
        var identity = await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false);
        var change = await desk.OpenAsync(identity.Supplier, request.Input, "portal", requestedBy: null, cancellationToken).ConfigureAwait(false);
        await activity.SupplierAsync(identity, "bank_change_requested", "bank_change", change.Id, request.Client, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await announcer.AnnounceAsync(identity.Supplier, change, SupplierBankChangeNoticeKind.Requested, cancellationToken).ConfigureAwait(false);
        return SupplierBankChangeDesk.ToOwnDto(change);
    }
}
