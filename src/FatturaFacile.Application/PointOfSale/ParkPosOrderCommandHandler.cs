// <copyright file="ParkPosOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="ParkPosOrderCommand"/>. A parked cart holds no number, stock or payment.</summary>
/// <param name="orders">The orders.</param>
/// <param name="lines">The order lines.</param>
/// <param name="builder">The cart preparation.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one parking, injected.")]
public sealed class ParkPosOrderCommandHandler(IRepository<PosOrder> orders, IRepository<PosOrderLine> lines, PosOrderBuilder builder, PosOrderPresenter presenter, IDateTimeProvider clock, IUnitOfWork unitOfWork) : IRequestHandler<ParkPosOrderCommand, PosOrderDto>
{
    /// <inheritdoc/>
    public Task<PosOrderDto> Handle(ParkPosOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosOrderDto> HandleCoreAsync(ParkPosOrderCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        var key = request.ClientOfflineUuid!.Value;
        var parked = (await orders.ListAsync(o => o.ClientOfflineUuid == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (parked is not null && PosOrderStatuses.IsSettled(parked.Status))
        {
            throw new ConflictException(
                "pos_order_already_completed",
                "The order is already completed.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = parked.OrderNumber });
        }

        var order = parked is null ? new PosOrder { ClientOfflineUuid = key } : (await orders.GetByIdAsync(parked.Id, cancellationToken).ConfigureAwait(false))!;
        // The document and its customer data are checked at checkout.
        var draft = await builder.BuildAsync(request, parked?.PosSessionId ?? request.PosSessionId!.Value, PosDocumentTypes.Receipt, cancellationToken).ConfigureAwait(false);
        order.PosSessionId = draft.Session.Id;
        order.PosTerminalId = draft.Terminal.Id;
        order.CustomerId = draft.Customer?.Id;
        order.PriceListId = draft.PriceListId;
        order.SubtotalNet = draft.SubtotalNet;
        order.TotalVat = draft.TotalVat;
        order.TotalGross = draft.TotalGross;
        order.Status = PosOrderStatuses.Parked;
        order.IssuedAt = request.IssuedAt?.UtcDateTime ?? clock.UtcNow;
        order.Note = request.Note;
        order.TableLabel = request.TableLabel;

        if (parked is null)
        {
            await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            foreach (var old in await lines.ListAsync(l => l.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(old);
            }
        }

        foreach (var line in draft.Lines)
        {
            line.PosOrderId = order.Id;
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        // Raises the version of the shift, so it cannot be closed while a cart is being parked.
        draft.Session.LastMovementAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
