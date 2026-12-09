// <copyright file="BookTicketCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Slots;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Handles <see cref="BookTicketCommand"/>. The harnesses of the sizes involved are checked against the stock of the slot in the
/// same transaction that stores the ticket.
/// </summary>
/// <param name="slots">The slots.</param>
/// <param name="availability">The availability engine.</param>
/// <param name="tickets">The tickets.</param>
/// <param name="lines">The ticket lines.</param>
/// <param name="reader">Reads the ticket back.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BookTicketCommandHandler(
    IRepository<SlotTemplate> slots,
    SlotAvailability availability,
    IRepository<Ticket> tickets,
    IRepository<TicketLine> lines,
    TicketReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<BookTicketCommand, TicketDto>
{
    /// <inheritdoc/>
    public Task<TicketDto> Handle(BookTicketCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<KeyValuePair<string, int>> MergeSameSizes(IReadOnlyList<TicketLineInput> input)
    {
        var merged = new List<KeyValuePair<string, int>>();
        foreach (var line in input)
        {
            var index = merged.FindIndex(m => string.Equals(m.Key, line.Size, StringComparison.Ordinal));
            if (index < 0)
            {
                merged.Add(new KeyValuePair<string, int>(line.Size!, line.Quantity!.Value));
            }
            else
            {
                merged[index] = new KeyValuePair<string, int>(line.Size!, merged[index].Value + line.Quantity!.Value);
            }
        }

        return merged;
    }

    private async Task<TicketDto> HandleCoreAsync(BookTicketCommand command, CancellationToken cancellationToken)
    {
        var slot = await slots.GetByIdAsync(command.SlotId!.Value, cancellationToken).ConfigureAwait(false) ?? throw AdventureParksErrors.SlotSelection();
        var date = command.SlotDate!.Value;
        var merged = MergeSameSizes(command.Lines!);
        if (!slot.IsOpenOn(date))
        {
            throw AdventureParksErrors.Closed(slot.Id, date);
        }

        var stock = (await availability.LoadAsync(date, cancellationToken).ConfigureAwait(false)).StockFor(slot);
        foreach (var (size, quantity) in merged)
        {
            var remaining = stock[size].Remaining;
            if (quantity > remaining)
            {
                throw AdventureParksErrors.SoldOut(size, quantity, remaining);
            }
        }

        var ticket = new Ticket(
            slot,
            date,
            await NewBookingCodeAsync(date, cancellationToken).ConfigureAwait(false),
            TicketCodes.NewPublicToken(),
            command.ContactName!,
            merged.Sum(m => m.Value))
        {
            ContactEmail = string.IsNullOrEmpty(command.ContactEmail) ? null : command.ContactEmail,
            ContactPhone = string.IsNullOrEmpty(command.ContactPhone) ? null : command.ContactPhone,
            PaymentStatus = string.IsNullOrEmpty(command.PaymentStatus) ? PaymentStatuses.Pending : command.PaymentStatus,
        };
        await tickets.AddAsync(ticket, cancellationToken).ConfigureAwait(false);
        foreach (var (size, quantity) in merged)
        {
            await lines.AddAsync(new TicketLine(ticket.Id, size, quantity), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(ticket.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> NewBookingCodeAsync(DateOnly date, CancellationToken cancellationToken)
    {
        while (true)
        {
            var code = TicketCodes.NewBookingCode(date);
            if (!await tickets.AnyAsync(t => t.BookingCode == code, cancellationToken).ConfigureAwait(false))
            {
                return code;
            }
        }
    }
}
