// <copyright file="ReviseQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="ReviseQuoteCommand"/>: only an open quote can be revised.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="reviser">The revision service.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReviseQuoteCommandHandler(
    IRepository<Quote> quotes,
    QuoteReviser reviser,
    ITenantCalendar calendar,
    IDateTimeProvider clock,
    QuoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReviseQuoteCommand, QuoteDto>
{
    /// <inheritdoc/>
    public Task<QuoteDto> Handle(ReviseQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteDto> HandleCoreAsync(ReviseQuoteCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), command.Id);
        QuoteLifecycleRules.AssertRevisable(quote);
        var date = command.Date.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var revision = await reviser.ReviseAsync(quote, command, date, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(revision, cancellationToken).ConfigureAwait(false);
    }
}
