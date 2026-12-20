// <copyright file="SubmitShortTimeClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SubmitShortTimeClaimCommand"/>.</summary>
/// <param name="claims">The finder and presenter of the cases and claims.</param>
/// <param name="claimRows">The claims.</param>
/// <param name="clock">The clock.</param>
public sealed class SubmitShortTimeClaimCommandHandler(ShortTimeClaims claims, IRepository<PayrollShortTimeClaim> claimRows, IDateTimeProvider clock)
    : IRequestHandler<SubmitShortTimeClaimCommand, PayrollShortTimeClaimDto>
{
    /// <inheritdoc/>
    public Task<PayrollShortTimeClaimDto> Handle(SubmitShortTimeClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollShortTimeClaimDto> HandleCoreAsync(SubmitShortTimeClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await claims.RequireClaimAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(claim.Status, PayrollShortTimeClaimStatuses.Submitted, StringComparison.Ordinal)
            || string.Equals(claim.Status, PayrollShortTimeClaimStatuses.Reimbursed, StringComparison.Ordinal))
        {
            throw PayrollErrors.ShortTimeClaimSubmitted();
        }

        claim.Status = PayrollShortTimeClaimStatuses.Submitted;
        claim.SubmittedAt = clock.UtcNow;
        claimRows.Update(claim);
        return await claims.PresentAsync(claim, cancellationToken).ConfigureAwait(false);
    }
}
