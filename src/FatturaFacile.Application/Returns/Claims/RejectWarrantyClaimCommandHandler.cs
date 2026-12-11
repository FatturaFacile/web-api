// <copyright file="RejectWarrantyClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Handles <see cref="RejectWarrantyClaimCommand"/> (Laravel "WarrantyService::reject"): only an open claim is refused, by an
/// approver, with the reason.
/// </summary>
/// <param name="reader">The claim reader.</param>
/// <param name="claims">The warranty claims.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectWarrantyClaimCommandHandler(
    WarrantyClaimReader reader,
    IRepository<WarrantyClaim> claims,
    ReturnsApprovalAccess access,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<RejectWarrantyClaimCommand, WarrantyClaimDto>
{
    /// <inheritdoc/>
    public Task<WarrantyClaimDto> Handle(RejectWarrantyClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarrantyClaimDto> HandleCoreAsync(RejectWarrantyClaimCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var claim = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(claim.Status, WarrantyClaimStatuses.Open, StringComparison.Ordinal))
        {
            throw ReturnsErrors.ClaimStatus(claim.Status, WarrantyClaimStatuses.Open);
        }

        claim.Reject(clock.UtcNow, command.Reason.Value!);
        claims.Update(claim);
        await events.RecordAsync(CreateWarrantyClaimCommandHandler.EventType, claim.Id, "claim_rejected", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(claim, cancellationToken).ConfigureAwait(false);
    }
}
