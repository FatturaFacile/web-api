// <copyright file="ApplyShortTimeClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ApplyShortTimeClaimCommand"/>.</summary>
/// <param name="claims">The finder and presenter of the cases and claims.</param>
/// <param name="claimRows">The claims.</param>
/// <param name="lines">The lines of the claims.</param>
/// <param name="inputs">The variable payroll inputs.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
public sealed class ApplyShortTimeClaimCommandHandler(
    ShortTimeClaims claims,
    IRepository<PayrollShortTimeClaim> claimRows,
    IRepository<PayrollShortTimeClaimLine> lines,
    IRepository<PayrollTimeInput> inputs,
    ITenantProvider tenant,
    IDateTimeProvider clock) : IRequestHandler<ApplyShortTimeClaimCommand, PayrollShortTimeClaimDto>
{
    /// <inheritdoc/>
    public Task<PayrollShortTimeClaimDto> Handle(ApplyShortTimeClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollShortTimeClaimDto> HandleCoreAsync(ApplyShortTimeClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await claims.RequireClaimAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (claim.AppliedAt is not null || string.Equals(claim.Status, PayrollShortTimeClaimStatuses.Applied, StringComparison.Ordinal))
        {
            throw PayrollErrors.ShortTimeClaimApplied();
        }

        var note = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Short-time work compensation {claim.Year:0000}-{claim.Month:00}");
        foreach (var line in await lines.ListAsync(l => l.ClaimId == claim.Id && l.Compensation > 0m, cancellationToken).ConfigureAwait(false))
        {
            var existing = (await inputs.ListAsync(
                i => i.EmployeeId == line.EmployeeId && i.Year == claim.Year && i.Month == claim.Month && i.WageTypeCode == ShortTimeClaims.WageTypeCode,
                cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            var input = existing ?? new PayrollTimeInput { EmployeeId = line.EmployeeId, Year = claim.Year, Month = claim.Month, WageTypeCode = ShortTimeClaims.WageTypeCode };
            input.Quantity = line.LostHours;
            input.Rate = line.LostHours > 0m ? FrontierDecimals.Round(line.Compensation / line.LostHours, 4) : 0m;
            input.Amount = line.Compensation;
            input.Note = note;
            if (existing is null)
            {
                input.AssignTenant(tenant.TenantId);
                await inputs.AddAsync(input, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                inputs.Update(input);
            }
        }

        if (string.Equals(claim.Status, PayrollShortTimeClaimStatuses.Calculated, StringComparison.Ordinal))
        {
            claim.Status = PayrollShortTimeClaimStatuses.Applied;
        }

        claim.AppliedAt = clock.UtcNow;
        claimRows.Update(claim);
        return await claims.PresentAsync(claim, cancellationToken).ConfigureAwait(false);
    }
}
