// <copyright file="GetTimeBankQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="GetTimeBankQuery"/>: both balances, the latest postings and the telework quota.</summary>
/// <param name="directory">The employees.</param>
/// <param name="profiles">The labour rules.</param>
/// <param name="bank">The time bank.</param>
/// <param name="summary">The meal vouchers and the telework quota.</param>
/// <param name="views">The views.</param>
/// <param name="postings">The postings.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetTimeBankQueryHandler(
    AttendanceDirectory directory,
    AttendanceProfiles profiles,
    AttendanceTimeBank bank,
    AttendanceSummary summary,
    AttendanceViews views,
    IRepository<AttTimeBankTransaction> postings,
    IQueryExecutor executor) : IRequestHandler<GetTimeBankQuery, AttTimeBankStatusDto>
{
    private const int LatestPostings = 50;

    /// <inheritdoc/>
    public Task<AttTimeBankStatusDto> Handle(GetTimeBankQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttTimeBankStatusDto> HandleCoreAsync(GetTimeBankQuery request, CancellationToken cancellationToken)
    {
        var userId = await directory.ResolveAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var employee = await directory.SummaryAsync(userId, cancellationToken).ConfigureAwait(false);
        var rules = await profiles.RulesAsync(userId, cancellationToken).ConfigureAwait(false);
        var ledger = await bank.PeekAsync(userId, cancellationToken).ConfigureAwait(false);
        var latest = await executor.ToListAsync(
            postings.Query().Where(t => t.UserId == userId).OrderByDescending(t => t.EffectiveDate).ThenByDescending(t => t.Id).Take(LatestPostings),
            cancellationToken).ConfigureAwait(false);
        return new AttTimeBankStatusDto
        {
            Employee = employee,
            Ledger = views.Ledger(ledger),
            Transactions = [.. latest.Select(views.Transaction)],
            MealVouchersMonth = await summary.MealVouchersThisMonthAsync(userId, cancellationToken).ConfigureAwait(false),
            Telework = summary.Telework(rules, ledger),
        };
    }
}
