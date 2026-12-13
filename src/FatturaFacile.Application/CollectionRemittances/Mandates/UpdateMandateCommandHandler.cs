// <copyright file="UpdateMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Handles <see cref="UpdateMandateCommand"/>.</summary>
/// <param name="store">The mandate reader and rules.</param>
public sealed class UpdateMandateCommandHandler(MandateStore store) : IRequestHandler<UpdateMandateCommand, MandateDto>
{
    /// <inheritdoc/>
    public Task<MandateDto> Handle(UpdateMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MandateDto> HandleCoreAsync(UpdateMandateCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!MandateStatuses.IsEditable(mandate.Status))
        {
            throw CollectionErrors.MandateNotEditable(mandate.Status);
        }

        await store.CheckReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        MandateStore.Apply(mandate, request);
        MandateStore.Check(mandate, checkBusinessDebtor: true);
        return await store.SaveAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
