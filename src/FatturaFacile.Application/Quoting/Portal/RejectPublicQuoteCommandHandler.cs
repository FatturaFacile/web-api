// <copyright file="RejectPublicQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Handles <see cref="RejectPublicQuoteCommand"/> (Laravel "RejectQuoteHandler"): the proposal is rejected with the reason and its
/// public link is closed.
/// </summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectPublicQuoteCommandHandler(
    PublicQuoteGate gate,
    IRepository<CpqQuote> quotes,
    QuoteAuditTrail audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RejectPublicQuoteCommand, PublicProposalStatusDto>
{
    /// <summary>The outcome of a rejection.</summary>
    public const string Rejected = "rejected";

    /// <inheritdoc/>
    public Task<PublicProposalStatusDto> Handle(RejectPublicQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicProposalStatusDto> HandleCoreAsync(RejectPublicQuoteCommand command, CancellationToken cancellationToken)
    {
        var reason = command.Reason!.Trim();
        var quote = await gate.ResolveAsync(command.Token, command.Session, allowClosed: false, cancellationToken).ConfigureAwait(false);
        quote.Reject(clock.UtcNow, reason);
        quotes.Update(quote);
        _ = await audit.RecordAsync(quote, "rejected", "customer", command.IpAddress, new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PublicProposalStatusDto(Rejected);
    }
}
