// <copyright file="RevokeQuoteSignatureLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="RevokeQuoteSignatureLinkCommand"/>: a link that is not pending is returned unchanged.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="requests">The signature links.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeQuoteSignatureLinkCommandHandler(
    IRepository<Quote> quotes,
    IRepository<QuoteSignatureRequest> requests,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RevokeQuoteSignatureLinkCommand, QuoteSignatureRequestDto>
{
    /// <inheritdoc />
    public Task<QuoteSignatureRequestDto> Handle(RevokeQuoteSignatureLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteSignatureRequestDto> HandleCoreAsync(RevokeQuoteSignatureLinkCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), command.QuoteId);
        QuoteRoleGate.EnsureUpdatable(quote);
        var requestId = command.RequestId;
        var link = (await requests.ListAsync(r => r.Id == requestId && r.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(QuoteSignatureRequest), requestId);
        link.Revoke(clock.UtcNow);
        requests.Update(link);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return QuoteSignatureRequestDto.From(link);
    }
}
