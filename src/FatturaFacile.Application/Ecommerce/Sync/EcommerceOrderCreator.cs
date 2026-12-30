// <copyright file="EcommerceOrderCreator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Creates the sales order of a shop order that was never imported: the goods leave through the shop, so the lines are
/// delivered, and the order is recorded in "ecommerce_mappings".
/// </summary>
/// <param name="customers">The resolver of the customers.</param>
/// <param name="composer">The composer of the lines.</param>
/// <param name="mediator">The mediator.</param>
/// <param name="orderItems">The lines of the sales orders.</param>
/// <param name="mappings">The mappings.</param>
/// <param name="events">The recorder of the document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EcommerceOrderCreator(
    EcommerceCustomerResolver customers,
    EcommerceOrderComposer composer,
    ISender mediator,
    IRepository<SalesOrderItem> orderItems,
    IRepository<EcommerceMapping> mappings,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork)
{
    /// <summary>Creates the sales order of a shop order.</summary>
    /// <param name="channel">The channel the order comes from.</param>
    /// <param name="remote">The shop order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<EcommerceImportResult> CreateAsync(EcommerceChannel channel, RemoteOrder remote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(remote);
        return CreateCoreAsync(channel, remote, cancellationToken);
    }

    private async Task<EcommerceImportResult> CreateCoreAsync(EcommerceChannel channel, RemoteOrder remote, CancellationToken cancellationToken)
    {
        // A customer without an order must not stay behind when the order is refused
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var contact = await customers.ResolveAsync(channel.Id, remote.Customer, cancellationToken).ConfigureAwait(false);

            // The sales order command looks the customer up in the database, so a new one is stored first
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var (lines, unresolved) = await composer.LinesAsync(channel.Id, remote, cancellationToken).ConfigureAwait(false);
            var order = await mediator.Send(
                new SaveSalesOrderCommand
                {
                    ContactId = new Optional<Guid?>(contact.Id),
                    Date = new Optional<DateOnly?>(remote.Date),
                    Currency = new Optional<string?>(remote.Currency),
                    Status = new Optional<string?>(EcommerceOrderStatusMap.LocalStatus(EcommerceChannelSecrets.ReadSettings(channel), remote)),
                    Notes = new Optional<string?>(await composer.NoteAsync(channel, remote, cancellationToken).ConfigureAwait(false)),
                    Items = new Optional<IReadOnlyList<SalesOrderLineInput>?>(lines),
                },
                cancellationToken).ConfigureAwait(false);
            foreach (var line in await orderItems.ListAsync(i => i.SalesOrderId == order.Id, cancellationToken).ConfigureAwait(false))
            {
                line.SetFulfillment(line.Quantity, line.QuantityReserved, line.QuantityInvoiced);
                orderItems.Update(line);
            }

            await mappings.AddAsync(
                new EcommerceMapping(channel.Id, EcommerceEntityTypes.Order, order.Id, remote.RemoteId) { ExtraDataJson = EcommerceOrderExtra.Write(previous: null, remote, unresolved) },
                cancellationToken).ConfigureAwait(false);
            await events.RecordAsync(
                DocumentTypes.SalesOrder,
                order.Id,
                "imported_from_ecommerce",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["channel_id"] = channel.Id, ["remote_id"] = remote.RemoteId },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return new EcommerceImportResult(EcommerceImportStatuses.Imported, order.Id);
        }
    }
}
