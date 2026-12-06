// <copyright file="SaveQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Handles <see cref="SaveQuoteCommand"/> (Laravel "SaveSalesDocument" create and update): the number comes from the
/// gapless quote series (never from the client), the lines and totals are computed in decimal arithmetic, and a status
/// change follows the state machine.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="events">The document timeline.</param>
/// <param name="rules">The lifecycle rules.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveQuoteCommandHandler(
    IRepository<Quote> quotes,
    QuoteLineStore lines,
    IDocumentSequence sequence,
    IDocumentEventRecorder events,
    QuoteLifecycleRules rules,
    QuoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveQuoteCommand, QuoteDto>
{
    /// <inheritdoc/>
    public Task<QuoteDto> Handle(SaveQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyHeader(Quote quote, SaveQuoteCommand command)
    {
        if (command.ContactId.HasValue)
        {
            quote.ChangeContact(command.ContactId.Value!.Value);
        }

        if (command.Date.HasValue)
        {
            quote.ChangeDate(command.Date.Value!.Value);
        }

        if (command.Currency.HasValue)
        {
            quote.ChangeCurrency(command.Currency.Value!);
        }

        if (command.ValidUntil.HasValue)
        {
            quote.SetValidUntil(command.ValidUntil.Value);
        }

        if (command.Notes.HasValue || command.CustomText.HasValue)
        {
            quote.SetTexts(command.Notes.Or(quote.Notes), command.CustomText.Or(quote.CustomText));
        }

        if (command.RevisionNotes.HasValue)
        {
            quote.SetRevisionNotes(command.RevisionNotes.Value);
        }

        if (command.AllowOptionalSelection.HasValue)
        {
            quote.SetAllowOptionalSelection(command.AllowOptionalSelection.Value ?? false);
        }
    }

    private async Task<QuoteDto> HandleCoreAsync(SaveQuoteCommand command, CancellationToken cancellationToken)
    {
        Quote quote;
        if (command.Id is { } id)
        {
            quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(Quote), id);
            await UpdateAsync(quote, command, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            quote = await CreateAsync(command, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(quote, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Quote> CreateAsync(SaveQuoteCommand command, CancellationToken cancellationToken)
    {
        var date = command.Date.Value!.Value;
        var number = await sequence.NextAsync(DocumentTypes.Quote, date.Year, cancellationToken).ConfigureAwait(false);
        var quote = new Quote(command.ContactId.Value!.Value, number.Number, date, command.Currency.Value!);
        ApplyHeader(quote, command);
        quote.StartGroup();
        if (command.Status.Value is { } status)
        {
            quote.ChangeStatus(status);
        }

        _ = await lines.WriteAsync(quote, command.Items.Value!, replace: false, cancellationToken).ConfigureAwait(false);
        await quotes.AddAsync(quote, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(DocumentTypes.Quote, quote.Id, "created", payload: null, cancellationToken).ConfigureAwait(false);
        return quote;
    }

    private async Task UpdateAsync(Quote quote, SaveQuoteCommand command, CancellationToken cancellationToken)
    {
        QuoteLifecycleRules.AssertEditable(quote);
        var requested = command.Status.Value is { } status && !string.Equals(status, quote.Status, StringComparison.Ordinal) ? status : null;
        if (requested is not null)
        {
            QuoteLifecycleRules.AssertTransition(quote.Status, requested);
        }

        if (command.Items.Value is { } items)
        {
            QuoteLifecycleRules.AssertLinesReplaceable(quote);
            _ = await lines.WriteAsync(quote, items, replace: true, cancellationToken).ConfigureAwait(false);
        }

        ApplyHeader(quote, command);
        if (requested is not null)
        {
            if (string.Equals(requested, QuoteStatus.Accepted, StringComparison.Ordinal))
            {
                await rules.AssertWithinValidityAsync(quote, cancellationToken).ConfigureAwait(false);
            }

            quote.ChangeStatus(requested);
        }

        await events.RecordAsync(DocumentTypes.Quote, quote.Id, "updated", payload: null, cancellationToken).ConfigureAwait(false);
    }
}
