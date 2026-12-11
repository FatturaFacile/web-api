// <copyright file="CloseRmaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="CloseRmaCommand"/> (Laravel "RmaService::close"): a resolved or rejected return is closed and final.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="rmas">The return authorisations.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseRmaCommandHandler(
    RmaReader reader,
    IRepository<Rma> rmas,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseRmaCommand, RmaDto>
{
    /// <inheritdoc/>
    public Task<RmaDto> Handle(CloseRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaDto> HandleCoreAsync(CloseRmaCommand command, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!RmaStatuses.CanMove(rma.Status, RmaStatuses.Closed))
        {
            throw ReturnsErrors.Transition(rma.Status, RmaStatuses.Closed);
        }

        rma.Close(clock.UtcNow);
        rmas.Update(rma);
        await events.RecordAsync(CreateRmaCommandHandler.EventType, rma.Id, "rma_closed", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
