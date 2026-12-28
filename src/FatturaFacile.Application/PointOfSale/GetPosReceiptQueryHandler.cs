// <copyright file="GetPosReceiptQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="GetPosReceiptQuery"/>.</summary>
/// <param name="orders">The orders.</param>
/// <param name="sessions">The shifts.</param>
/// <param name="terminals">The tills.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="lines">The order lines.</param>
/// <param name="users">The users.</param>
/// <param name="presenter">The presenter.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one receipt, injected.")]
public sealed class GetPosReceiptQueryHandler(
    IRepository<PosOrder> orders,
    IRepository<PosSession> sessions,
    IRepository<PosTerminal> terminals,
    IRepository<Contact> contacts,
    IRepository<PosOrderLine> lines,
    IUserDirectory users,
    PosOrderPresenter presenter) : IRequestHandler<GetPosReceiptQuery, PosReceiptDto>
{
    /// <inheritdoc/>
    public Task<PosReceiptDto> Handle(GetPosReceiptQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosReceiptDto> HandleCoreAsync(GetPosReceiptQuery request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosOrder), request.Id);
        var session = (await sessions.GetByIdAsync(order.PosSessionId, cancellationToken).ConfigureAwait(false))!;
        // A deleted till still prints: its sales stay.
        var terminal = await terminals.GetByIdAsync(order.PosTerminalId, cancellationToken).ConfigureAwait(false);
        var cashier = await users.FindAsync(session.UserId, cancellationToken).ConfigureAwait(false);
        var customer = order.CustomerId is { } id ? await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var dto = await presenter.PresentAsync(order, cancellationToken).ConfigureAwait(false);
        var rows = await lines.ListAsync(l => l.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        return new PosReceiptDto(
            dto.OrderNumber,
            dto.IssuedAt,
            dto.Status,
            new PosReceiptTerminalDto(order.PosTerminalId, terminal?.TerminalCode ?? string.Empty, terminal?.Name ?? string.Empty, terminal?.Jurisdiction ?? string.Empty),
            new PosCashierDto(session.UserId, cashier?.Name),
            customer is null ? null : PosCustomerRows.From(customer),
            dto.Lines,
            PosTotals.ByRate(rows),
            new PosReceiptTotalsDto(dto.SubtotalNet, dto.TotalVat, dto.TotalGross, dto.PayableTotal),
            dto.CashRoundingAdjustment,
            dto.Payments,
            dto.ChangeGiven,
            new PosReceiptDocumentDto(dto.DocumentType, dto.Invoice?.InvoiceNumber),
            dto.Invoice?.QrBillUrl);
    }
}
