// <copyright file="SaveCpqQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Handles <see cref="SaveCpqQuoteCommand"/> (Laravel "CreateQuoteHandler" and "UpdateDraftQuoteHandler"): a frozen revision
/// answers 422.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="writer">The draft writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCpqQuoteCommandHandler(IRepository<CpqQuote> quotes, QuoteDraftWriter writer, IUnitOfWork unitOfWork) : IRequestHandler<SaveCpqQuoteCommand, CpqQuoteDto>
{
    /// <inheritdoc/>
    public Task<CpqQuoteDto> Handle(SaveCpqQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CpqQuoteDto> HandleCoreAsync(SaveCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        CpqQuoteAggregate saved;
        if (command.Id is { } id)
        {
            var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
            saved = await writer.UpdateAsync(quote, command, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            saved = await writer.CreateAsync(command, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CpqQuotePresenter.Present(saved.Quote, saved.Sections, saved.Lines);
    }
}
