// <copyright file="SuspendMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Handles <see cref="SuspendMandateCommand"/>.</summary>
/// <param name="store">The mandate reader.</param>
public sealed class SuspendMandateCommandHandler(MandateStore store) : IRequestHandler<SuspendMandateCommand, MandateDto>
{
    /// <inheritdoc/>
    public Task<MandateDto> Handle(SuspendMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MandateDto> HandleCoreAsync(SuspendMandateCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(mandate.Status, MandateStatuses.Active, StringComparison.Ordinal))
        {
            throw CollectionErrors.MandateNotSuspendable(mandate.Status);
        }

        mandate.Status = MandateStatuses.Suspended;
        return await store.SaveAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
