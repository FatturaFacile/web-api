// <copyright file="ReconcileItalianVatLipeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Refreshes the reconciliation.
/// </summary>
/// <param name="store">The store.</param>
public sealed class ReconcileItalianVatLipeCommandHandler(ItalianVatLipeStore store) : IRequestHandler<ReconcileItalianVatLipeCommand, ItalianVatLipeDto>
{
    /// <inheritdoc />
    public Task<ItalianVatLipeDto> Handle(ReconcileItalianVatLipeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatLipeDto> HandleCoreAsync(ReconcileItalianVatLipeCommand command, CancellationToken cancellationToken)
    {
        var communication = await store.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await store.RefreshAsync(communication, cancellationToken).ConfigureAwait(false);
        return ItalianVatLipePresenter.Present(communication);
    }
}
