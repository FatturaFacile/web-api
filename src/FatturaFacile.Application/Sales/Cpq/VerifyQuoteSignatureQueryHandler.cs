// <copyright file="VerifyQuoteSignatureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="VerifyQuoteSignatureQuery"/>.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="requests">The signature links.</param>
/// <param name="lines">The lines of the quotes.</param>
public sealed class VerifyQuoteSignatureQueryHandler(IRepository<Quote> quotes, IRepository<QuoteSignatureRequest> requests, QuoteLineStore lines)
    : IRequestHandler<VerifyQuoteSignatureQuery, QuoteSignatureVerificationDto>
{
    /// <inheritdoc />
    public Task<QuoteSignatureVerificationDto> Handle(VerifyQuoteSignatureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool SameHash(string expected, string actual) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(actual));

    private async Task<QuoteSignatureVerificationDto> HandleCoreAsync(VerifyQuoteSignatureQuery query, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(query.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), query.QuoteId);
        var requestId = query.RequestId;
        var link = (await requests.ListAsync(r => r.Id == requestId && r.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(QuoteSignatureRequest), requestId);
        var actual = QuotePayloadHasher.Hash(quote, await lines.ListAsync(quote.Id, cancellationToken).ConfigureAwait(false));
        var valid = string.Equals(link.Status, QuoteSignatureStatuses.SignedOnline, StringComparison.Ordinal)
            && link.PayloadHash is { } expected
            && SameHash(expected, actual);
        return new QuoteSignatureVerificationDto(valid, link.PayloadHash, actual);
    }
}
