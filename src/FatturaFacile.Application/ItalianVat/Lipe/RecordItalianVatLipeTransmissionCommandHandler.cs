// <copyright file="RecordItalianVatLipeTransmissionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ItalianVat;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Only a ready file can be recorded as transmitted.
/// </summary>
/// <param name="store">The store.</param>
/// <param name="clock">The clock.</param>
public sealed class RecordItalianVatLipeTransmissionCommandHandler(ItalianVatLipeStore store, IDateTimeProvider clock)
    : IRequestHandler<RecordItalianVatLipeTransmissionCommand, ItalianVatLipeDto>
{
    /// <inheritdoc />
    public Task<ItalianVatLipeDto> Handle(RecordItalianVatLipeTransmissionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatLipeDto> HandleCoreAsync(RecordItalianVatLipeTransmissionCommand command, CancellationToken cancellationToken)
    {
        var communication = await store.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(communication.Status, ItalianVatLipeStatuses.Ready, StringComparison.Ordinal))
        {
            throw ItalianVatRefusals.LipeNotReady("status");
        }

        communication.MarkTransmitted(command.Protocol!, command.TransmittedAt ?? clock.UtcNow);
        await store.SaveAsync(communication, cancellationToken).ConfigureAwait(false);
        return ItalianVatLipePresenter.Present(communication);
    }
}
