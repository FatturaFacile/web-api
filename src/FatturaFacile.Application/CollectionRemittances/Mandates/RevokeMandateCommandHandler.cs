// <copyright file="RevokeMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Handles <see cref="RevokeMandateCommand"/>.</summary>
/// <param name="store">The mandate reader.</param>
/// <param name="time">The clock.</param>
public sealed class RevokeMandateCommandHandler(MandateStore store, TimeProvider time) : IRequestHandler<RevokeMandateCommand, MandateDto>
{
    /// <inheritdoc/>
    public Task<MandateDto> Handle(RevokeMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MandateDto> HandleCoreAsync(RevokeMandateCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (MandateStatuses.IsClosed(mandate.Status))
        {
            throw CollectionErrors.MandateNotRevocable(mandate.Status);
        }

        mandate.Status = MandateStatuses.Revoked;
        mandate.RevokedAt = time.GetUtcNow().UtcDateTime;
        mandate.RevocationReason = request.Reason.Value;
        return await store.SaveAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
