// <copyright file="SaveSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="SaveSalesOrderCommand"/> (Laravel "SaveSalesDocument" create order and update): the number comes
/// from the gapless order series (never from the client), the lines and totals are computed in decimal arithmetic, and a
/// status change follows the state machine. An order created or moved to "confirmed" is confirmed, one moved to
/// "cancelled" is cancelled.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="registrar">The service that numbers and registers a new order.</param>
/// <param name="events">The document timeline.</param>
/// <param name="transitions">The confirmation and cancellation service.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
public sealed class SaveSalesOrderCommandHandler(
    IRepository<SalesOrder> orders,
    SalesOrderLineStore lines,
    SalesOrderRegistrar registrar,
    IDocumentEventRecorder events,
    SalesOrderTransitions transitions,
    SalesOrderAssembler assembler,
    IUnitOfWork unitOfWork,
    IAcademyErpEventPublisher academy)
    : IRequestHandler<SaveSalesOrderCommand, SalesOrderDto>
{
    /// <summary>
    /// The reason recorded when an update moves the order to "cancelled".
    /// </summary>
    public const string CancelledFromApiReason = "cancelled from the sales API";

    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(SaveSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyHeader(SalesOrder order, SaveSalesOrderCommand command)
    {
        if (command.ContactId.HasValue)
        {
            order.ChangeContact(command.ContactId.Value!.Value);
        }

        if (command.Date.HasValue)
        {
            order.ChangeDate(command.Date.Value!.Value);
        }

        if (command.Currency.HasValue)
        {
            order.ChangeCurrency(command.Currency.Value!);
        }

        if (command.DueDate.HasValue)
        {
            order.SetDueDate(command.DueDate.Value);
        }

        if (command.Notes.HasValue)
        {
            order.SetNotes(command.Notes.Value);
        }

        if (command.Incoterm.HasValue || command.IncotermPlace.HasValue)
        {
            order.SetIncoterm(command.Incoterm.Or(order.Incoterm), command.IncotermPlace.Or(order.IncotermPlace));
        }
    }

    private async Task<SalesOrderDto> HandleCoreAsync(SaveSalesOrderCommand command, CancellationToken cancellationToken)
    {
        SalesOrder order;
        var isNew = false;
        if (command.Id is { } id)
        {
            order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(SalesOrder), id);
            await UpdateAsync(order, command, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            order = await CreateAsync(command, cancellationToken).ConfigureAwait(false);
            isNew = true;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (isNew)
        {
            await academy.PublishAsync(
                AcademyErpEvents.SalesOrderCreated,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["sales_order_id"] = order.Id },
                cancellationToken).ConfigureAwait(false);
        }

        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }

    private async Task<SalesOrder> CreateAsync(SaveSalesOrderCommand command, CancellationToken cancellationToken)
    {
        var requested = command.Status.Value ?? SalesOrderStatus.Draft;
        var confirm = string.Equals(requested, SalesOrderStatus.Confirmed, StringComparison.Ordinal);
        var order = await registrar.RegisterAsync(
            command.ContactId.Value!.Value,
            command.Date.Value!.Value,
            command.Currency.Value!,
            created =>
            {
                ApplyHeader(created, command);
                if (!confirm)
                {
                    created.ChangeStatus(requested);
                }
            },
            command.Items.Value!,
            cancellationToken).ConfigureAwait(false);
        if (confirm)
        {
            await transitions.ConfirmAsync(order, cancellationToken).ConfigureAwait(false);
        }

        return order;
    }

    private async Task UpdateAsync(SalesOrder order, SaveSalesOrderCommand command, CancellationToken cancellationToken)
    {
        var requested = command.Status.Value is { } status && !string.Equals(status, order.Status, StringComparison.Ordinal) ? status : null;
        if (requested is not null)
        {
            SalesOrderLifecycleRules.AssertTransition(order.Status, requested);
        }

        if (command.Items.Value is { } items)
        {
            var stored = await lines.ListAsync(order.Id, cancellationToken).ConfigureAwait(false);
            SalesOrderLifecycleRules.AssertLinesReplaceable(order, stored);
            _ = await lines.WriteAsync(order, items, replace: true, cancellationToken).ConfigureAwait(false);
        }

        ApplyHeader(order, command);
        if (requested is not null)
        {
            await ApplyStatusAsync(order, requested, cancellationToken).ConfigureAwait(false);
        }

        await events.RecordAsync(DocumentTypes.SalesOrder, order.Id, "updated", payload: null, cancellationToken).ConfigureAwait(false);
    }

    private Task ApplyStatusAsync(SalesOrder order, string status, CancellationToken cancellationToken)
    {
        if (string.Equals(status, SalesOrderStatus.Confirmed, StringComparison.Ordinal))
        {
            return transitions.ConfirmAsync(order, cancellationToken);
        }

        if (string.Equals(status, SalesOrderStatus.Cancelled, StringComparison.Ordinal))
        {
            return transitions.CancelAsync(order, CancelledFromApiReason, cancellationToken);
        }

        order.ChangeStatus(status);
        return Task.CompletedTask;
    }
}
