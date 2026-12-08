// <copyright file="RecordItalianVatLipeRejectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Only a ready or transmitted file can be rejected; it is then corrected and generated again.
/// </summary>
/// <param name="store">The store.</param>
public sealed class RecordItalianVatLipeRejectionCommandHandler(ItalianVatLipeStore store)
    : IRequestHandler<RecordItalianVatLipeRejectionCommand, ItalianVatLipeDto>
{
    /// <inheritdoc />
    public Task<ItalianVatLipeDto> Handle(RecordItalianVatLipeRejectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatLipeDto> HandleCoreAsync(RecordItalianVatLipeRejectionCommand command, CancellationToken cancellationToken)
    {
        var communication = await store.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (communication.Status is not (ItalianVatLipeStatuses.Ready or ItalianVatLipeStatuses.Transmitted))
        {
            throw ItalianVatRefusals.LipeNotReady("status");
        }

        communication.MarkRejected(command.Reason!);
        await store.SaveAsync(communication, cancellationToken).ConfigureAwait(false);
        return ItalianVatLipePresenter.Present(communication);
    }
}
