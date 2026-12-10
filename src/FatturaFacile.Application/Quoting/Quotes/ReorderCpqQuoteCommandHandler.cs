// <copyright file="ReorderCpqQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Handles <see cref="ReorderCpqQuoteCommand"/> (Laravel "ReorderQuoteLinesHandler"): a frozen revision answers 422.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="writer">The draft writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReorderCpqQuoteCommandHandler(IRepository<CpqQuote> quotes, QuoteDraftWriter writer, IUnitOfWork unitOfWork) : IRequestHandler<ReorderCpqQuoteCommand, CpqQuoteDto>
{
    /// <inheritdoc/>
    public Task<CpqQuoteDto> Handle(ReorderCpqQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CpqQuoteDto> HandleCoreAsync(ReorderCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
        IReadOnlyList<Guid> sectionOrder = [.. command.SectionOrder.Value!.Select(s => Guid.Parse(s, CultureInfo.InvariantCulture))];
        IReadOnlyList<(Guid Id, Guid? SectionId)> lineOrder = [.. command.LineOrder.Value!.Select(l => (l.Id.Value!.Value, l.SectionId.Value))];
        var saved = await writer.ReorderAsync(quote, sectionOrder, lineOrder, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CpqQuotePresenter.Present(saved.Quote, saved.Sections, saved.Lines);
    }
}
