// <copyright file="SyncSignatureTrustListsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Handles <see cref="SyncSignatureTrustListsCommand"/>. The outcome of every list, a failure included, is saved before the answer: when
/// every list asked for failed the request answers 502, otherwise the state of all the lists.
/// </summary>
/// <param name="lists">The trusted lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncSignatureTrustListsCommandHandler(SignatureTrustLists lists, IUnitOfWork unitOfWork)
    : IRequestHandler<SyncSignatureTrustListsCommand, SignatureTrustListsDto>
{
    /// <inheritdoc/>
    public Task<SignatureTrustListsDto> Handle(SyncSignatureTrustListsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureTrustListsDto> HandleCoreAsync(SyncSignatureTrustListsCommand request, CancellationToken cancellationToken)
    {
        IReadOnlyCollection<string> sources = request.Source is { } source ? [source] : SignatureTrustSources.All.ToList();
        var result = await lists.SyncAsync(sources, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result.Synced == 0
            ? throw new UpstreamFailureException("signature_trust_list_sync_failed", "The trusted lists could not be read.")
            : await lists.StatusAsync(cancellationToken).ConfigureAwait(false);
    }
}
