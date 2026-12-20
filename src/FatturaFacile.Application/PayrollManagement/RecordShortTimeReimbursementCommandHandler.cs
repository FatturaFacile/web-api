// <copyright file="RecordShortTimeReimbursementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="RecordShortTimeReimbursementCommand"/>.</summary>
/// <param name="claims">The finder and presenter of the cases and claims.</param>
/// <param name="claimRows">The claims.</param>
/// <param name="clock">The clock.</param>
public sealed class RecordShortTimeReimbursementCommandHandler(ShortTimeClaims claims, IRepository<PayrollShortTimeClaim> claimRows, IDateTimeProvider clock)
    : IRequestHandler<RecordShortTimeReimbursementCommand, PayrollShortTimeClaimDto>
{
    /// <inheritdoc/>
    public Task<PayrollShortTimeClaimDto> Handle(RecordShortTimeReimbursementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollShortTimeClaimDto> HandleCoreAsync(RecordShortTimeReimbursementCommand request, CancellationToken cancellationToken)
    {
        var claim = await claims.RequireClaimAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(claim.Status, PayrollShortTimeClaimStatuses.Reimbursed, StringComparison.Ordinal))
        {
            throw PayrollErrors.ShortTimeClaimReimbursed();
        }

        if (!string.Equals(claim.Status, PayrollShortTimeClaimStatuses.Submitted, StringComparison.Ordinal))
        {
            throw PayrollErrors.ShortTimeClaimNotSubmitted();
        }

        claim.ReimbursedAmount = FrontierDecimals.Round(request.Amount.Value!.Value);
        claim.ReimbursedOn = request.PaidOn.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        claim.Status = PayrollShortTimeClaimStatuses.Reimbursed;
        claimRows.Update(claim);
        return await claims.PresentAsync(claim, cancellationToken).ConfigureAwait(false);
    }
}
