// <copyright file="CreateQuoteSignatureLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="CreateQuoteSignatureLinkCommand"/>: the link is refused while the quote needs an approval it has not got.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="requests">The signature links.</param>
/// <param name="links">The signature link rules.</param>
/// <param name="events">The document events.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateQuoteSignatureLinkCommandHandler(
    IRepository<Quote> quotes,
    IRepository<QuoteSignatureRequest> requests,
    QuoteSignatureLinks links,
    IDocumentEventRecorder events,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateQuoteSignatureLinkCommand, QuoteSignatureLinkDto>
{
    /// <inheritdoc />
    public Task<QuoteSignatureLinkDto> Handle(CreateQuoteSignatureLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteSignatureLinkDto> HandleCoreAsync(CreateQuoteSignatureLinkCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), command.QuoteId);
        QuoteRoleGate.EnsureUpdatable(quote);
        await links.AssertCustomerReadyAsync(quote, cancellationToken).ConfigureAwait(false);
        var token = QuoteSignatureToken.Create();
        var locale = CpqLocales.IsSupported(command.Locale) ? command.Locale! : CpqLocales.Default;
        var expiresAt = clock.UtcNow.AddHours(command.ValidityHours ?? QuoteSignatureLinks.DefaultValidityHours);
        var link = new QuoteSignatureRequest(quote.Id, QuoteSignatureToken.Hash(token), locale, expiresAt);
        link.AssignTenant(quote.TenantId);
        await requests.AddAsync(link, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "signature_link_created",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["signature_request_id"] = link.Id, ["expires_at"] = expiresAt },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new QuoteSignatureLinkDto(QuoteSignatureRequestDto.From(link), token);
    }
}
