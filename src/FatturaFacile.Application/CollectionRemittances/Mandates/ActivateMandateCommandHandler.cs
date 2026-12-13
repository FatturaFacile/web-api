// <copyright file="ActivateMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Handles <see cref="ActivateMandateCommand"/>.</summary>
/// <param name="store">The mandate reader and rules.</param>
public sealed class ActivateMandateCommandHandler(MandateStore store) : IRequestHandler<ActivateMandateCommand, MandateDto>
{
    /// <inheritdoc/>
    public Task<MandateDto> Handle(ActivateMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MandateDto> HandleCoreAsync(ActivateMandateCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!MandateStatuses.IsEditable(mandate.Status))
        {
            throw CollectionErrors.MandateNotActivatable(mandate.Status);
        }

        if (mandate.SignedMandateDocumentPath is null || mandate.SignedAt is null)
        {
            throw CollectionErrors.DocumentRequired();
        }

        MandateStore.Check(mandate, checkBusinessDebtor: true);
        if (string.Equals(mandate.SchemeType, MandateSchemes.SepaB2B, StringComparison.Ordinal) && !mandate.BankMandateRegistered)
        {
            throw CollectionErrors.BankMandateNotRegistered();
        }

        mandate.Status = MandateStatuses.Active;
        mandate.RevokedAt = null;
        mandate.RevocationReason = null;
        return await store.SaveAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
