// <copyright file="RunLeaveAccrualsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="RunLeaveAccrualsCommand"/>.</summary>
/// <param name="balances">The balances.</param>
/// <param name="postings">The accrual journal.</param>
/// <param name="types">The leave types.</param>
/// <param name="policies">The policies.</param>
/// <param name="employees">The employees.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunLeaveAccrualsCommandHandler(
    IRepository<LeaveBalance> balances,
    IRepository<LeaveAccrualPosting> postings,
    IRepository<LeaveType> types,
    IRepository<LeaveAccrualPolicy> policies,
    IRepository<Employee> employees,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RunLeaveAccrualsCommand, LeaveAccrualsDto>
{
    /// <inheritdoc/>
    public Task<LeaveAccrualsDto> Handle(RunLeaveAccrualsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveAccrualsDto> HandleCoreAsync(RunLeaveAccrualsCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var year = request.FiscalYear.Or(fallback: null) ?? now.Year;
        var month = request.Month.Or(fallback: null) is { } sent && sent is >= 1 and <= 12 ? sent : now.Month;
        var day = new DateOnly(year, month, 1);

        var open = await balances.ListAsync(x => x.FiscalYear == year, cancellationToken).ConfigureAwait(false);
        var typeById = (await types.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var policiesByType = (await policies.ListAsync(x => x.IsActive, cancellationToken).ConfigureAwait(false)).ToLookup(x => x.LeaveTypeId);
        Guid[] employeeIds = [.. open.Select(x => x.EmployeeId).Distinct()];
        var employeeById = (await employees.ListAsync(x => employeeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var prefix = year.ToString("D4", CultureInfo.InvariantCulture) + "-";
        var done = (await postings.ListAsync(x => x.Period.StartsWith(prefix), cancellationToken).ConfigureAwait(false))
            .Select(x => (x.LeaveBalanceId, x.Period))
            .ToHashSet();

        var processed = 0;
        foreach (var balance in open)
        {
            if (!typeById.TryGetValue(balance.LeaveTypeId, out var type) || !employeeById.TryGetValue(balance.EmployeeId, out var employee))
            {
                continue;
            }

            var policy = LeaveAccrualCalculator.PolicyFor(policiesByType[type.Id], employee.EmploymentType, day);
            var period = LeaveAccrualCalculator.Period(policy, year, month);
            if (done.Contains((balance.Id, period)) || LeaveAccrualCalculator.Accrue(balance, type, policy, employee.FteRatio) is not { } hours)
            {
                continue;
            }

            balance.LastAccruedAt = now;
            balances.Update(balance);
            await postings.AddAsync(new LeaveAccrualPosting { LeaveBalanceId = balance.Id, AccrualPolicyId = policy?.Id, Period = period, Hours = hours }, cancellationToken).ConfigureAwait(false);
            processed++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new LeaveAccrualsDto(processed);
    }
}
