// <copyright file="RequestPublicQuoteChangesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="RequestPublicQuoteChangesCommand"/>.
/// </summary>
/// <param name="links">The signature link rules.</param>
/// <param name="requests">The signature links.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestPublicQuoteChangesCommandHandler(
    QuoteSignatureLinks links,
    IRepository<QuoteSignatureRequest> requests,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RequestPublicQuoteChangesCommand, QuoteSignatureRequestDto>
{
    private const int UserAgentMaxLength = 500;

    /// <inheritdoc />
    public Task<QuoteSignatureRequestDto> Handle(RequestPublicQuoteChangesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteSignatureRequestDto> HandleCoreAsync(RequestPublicQuoteChangesCommand command, CancellationToken cancellationToken)
    {
        var link = await links.ResolveAsync(command.Token, cancellationToken).ConfigureAwait(false);
        var agent = command.UserAgent is { Length: > UserAgentMaxLength } text ? text[..UserAgentMaxLength] : command.UserAgent;
        link.MarkChangesRequested(command.Message!, command.IpAddress, agent);
        requests.Update(link);
        await events.RecordAsync(
            DocumentTypes.Quote,
            link.QuoteId,
            "changes_requested",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["signature_request_id"] = link.Id, ["message"] = command.Message },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return QuoteSignatureRequestDto.From(link);
    }
}
