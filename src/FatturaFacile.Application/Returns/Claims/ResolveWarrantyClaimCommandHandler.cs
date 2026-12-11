// <copyright file="ResolveWarrantyClaimCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="ResolveWarrantyClaimCommand"/> (Laravel "WarrantyService::resolve"): only an accepted claim is settled.
/// </summary>
/// <param name="reader">The claim reader.</param>
/// <param name="claims">The warranty claims.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveWarrantyClaimCommandHandler(
    WarrantyClaimReader reader,
    IRepository<WarrantyClaim> claims,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<ResolveWarrantyClaimCommand, WarrantyClaimDto>
{
    /// <inheritdoc/>
    public Task<WarrantyClaimDto> Handle(ResolveWarrantyClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarrantyClaimDto> HandleCoreAsync(ResolveWarrantyClaimCommand command, CancellationToken cancellationToken)
    {
        var claim = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(claim.Status, WarrantyClaimStatuses.Accepted, StringComparison.Ordinal))
        {
            throw ReturnsErrors.ClaimStatus(claim.Status, WarrantyClaimStatuses.Accepted);
        }

        claim.Resolve(clock.UtcNow);
        claims.Update(claim);
        await events.RecordAsync(CreateWarrantyClaimCommandHandler.EventType, claim.Id, "claim_resolved", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(claim, cancellationToken).ConfigureAwait(false);
    }
}
