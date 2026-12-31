// <copyright file="CalculateShortTimeClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="CalculateShortTimeClaimCommand"/>.</summary>
/// <param name="claimsOfCases">The finder and presenter of the cases and claims.</param>
/// <param name="claims">The claims.</param>
/// <param name="lines">The lines of the claims.</param>
/// <param name="employees">The employees.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CalculateShortTimeClaimCommandHandler(
    ShortTimeClaims claimsOfCases,
    IRepository<PayrollShortTimeClaim> claims,
    IRepository<PayrollShortTimeClaimLine> lines,
    PayrollEmployees employees,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CalculateShortTimeClaimCommand, PayrollShortTimeClaimDto>
{
    private const decimal MonthsPerYear = 12m;

    /// <inheritdoc/>
    public Task<PayrollShortTimeClaimDto> Handle(CalculateShortTimeClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollShortTimeClaimDto> HandleCoreAsync(CalculateShortTimeClaimCommand request, CancellationToken cancellationToken)
    {
        var shortTimeCase = await claimsOfCases.RequireCaseAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var items = request.Employees!;
        var known = await employees.ByIdAsync([.. items.Select(i => i.EmployeeId!.Value).Distinct()], cancellationToken).ConfigureAwait(false);
        for (var index = 0; index < items.Count; index++)
        {
            if (!known.ContainsKey(items[index].EmployeeId!.Value))
            {
                throw PayrollErrors.ShortTimeEmployeeInvalid(index);
            }
        }

        var now = clock.UtcNow;
        var year = request.Year.Value ?? now.Year;
        var month = request.Month.Value ?? now.Month;
        var existing = (await claims.ListAsync(c => c.CaseId == shortTimeCase.Id && c.Year == year && c.Month == month, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null && !string.Equals(existing.Status, PayrollShortTimeClaimStatuses.Calculated, StringComparison.Ordinal))
        {
            throw string.Equals(existing.Status, PayrollShortTimeClaimStatuses.Applied, StringComparison.Ordinal)
                ? PayrollErrors.ShortTimeClaimApplied()
                : PayrollErrors.ShortTimeClaimLocked();
        }

        var claim = existing ?? new PayrollShortTimeClaim { CaseId = shortTimeCase.Id, Year = year, Month = month };
        if (existing is null)
        {
            claim.AssignTenant(tenant.TenantId);
            await claims.AddAsync(claim, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            foreach (var old in await lines.ListAsync(l => l.ClaimId == claim.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(old);
            }
        }

        var lostHours = 0m;
        var compensation = 0m;
        foreach (var item in items)
        {
            var result = ShortTimeCalculator.Calculate(known[item.EmployeeId!.Value].BaseAnnualSalary / MonthsPerYear, item);
            var line = new PayrollShortTimeClaimLine
            {
                ClaimId = claim.Id,
                EmployeeId = item.EmployeeId.Value,
                TargetHours = item.TargetHours ?? 0m,
                WorkedHours = item.WorkedHours ?? 0m,
                AbsenceHours = item.AbsenceHours ?? 0m,
                OvertimeHours = item.OvertimeHours ?? 0m,
                RegularAllowances = item.RegularAllowances ?? 0m,
                Consented = item.Consented ?? false,
                InsuredSalary = result.InsuredSalary,
                LostHours = result.LostHours,
                HourlyWage = result.HourlyWage,
                Compensation = result.Compensation,
            };
            line.AssignTenant(tenant.TenantId);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            lostHours += result.LostHours;
            compensation += result.Compensation;
        }

        claim.Status = PayrollShortTimeClaimStatuses.Calculated;
        claim.TotalLostHours = FrontierDecimals.Round(lostHours);
        claim.TotalCompensation = FrontierDecimals.Round(compensation);
        if (existing is not null)
        {
            claims.Update(claim);
        }

        // The answer lists the lines from the store, so they are saved first
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await claimsOfCases.PresentAsync(claim, cancellationToken).ConfigureAwait(false);
    }
}
