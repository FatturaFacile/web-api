// <copyright file="RejectRmaCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="RejectRmaCommand"/> (Laravel "RmaService::reject"): a requested, approved or inspected return is refused, by an
/// approver of the returns.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="rmas">The return authorisations.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectRmaCommandHandler(
    RmaReader reader,
    IRepository<Rma> rmas,
    ReturnsApprovalAccess access,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<RejectRmaCommand, RmaDto>
{
    /// <inheritdoc/>
    public Task<RmaDto> Handle(RejectRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaDto> HandleCoreAsync(RejectRmaCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!RmaStatuses.CanMove(rma.Status, RmaStatuses.Rejected))
        {
            throw ReturnsErrors.Transition(rma.Status, RmaStatuses.Rejected);
        }

        rma.Reject(clock.UtcNow, command.Reason.Value!);
        rmas.Update(rma);
        await events.RecordAsync(CreateRmaCommandHandler.EventType, rma.Id, "rma_rejected", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
