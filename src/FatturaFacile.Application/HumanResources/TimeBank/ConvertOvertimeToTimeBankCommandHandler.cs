// <copyright file="ConvertOvertimeToTimeBankCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Handles <see cref="ConvertOvertimeToTimeBankCommand"/>: only the managers of the working time convert overtime.</summary>
/// <param name="actors">The actors.</param>
/// <param name="book">The time bank.</param>
/// <param name="overtime">The overtime calculator.</param>
/// <param name="rules">The overtime rules.</param>
/// <param name="entries">The ledger.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConvertOvertimeToTimeBankCommandHandler(
    TimeActors actors,
    TimeBankBook book,
    OvertimeCalculator overtime,
    IRepository<OvertimeRule> rules,
    IRepository<TimeBankEntry> entries,
    IMapper mapper) : IRequestHandler<ConvertOvertimeToTimeBankCommand, TimeBankConversionDto>
{
    private const string MonthFormat = "yyyy-MM";

    /// <inheritdoc/>
    public Task<TimeBankConversionDto> Handle(ConvertOvertimeToTimeBankCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeBankConversionDto> HandleCoreAsync(ConvertOvertimeToTimeBankCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var employeeId = request.EmployeeId.Value!.Value;
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var month = request.Month.Value!;
        var from = DateOnly.ParseExact(month, MonthFormat, CultureInfo.InvariantCulture);
        var to = from.AddMonths(1).AddDays(-1);
        var today = book.Today;
        return await book.WriteAsync(employeeId, today, () => ConvertAsync(employeeId, month, (from, to), today, cancellationToken), cancellationToken).ConfigureAwait(false);
    }

    private async Task<TimeBankConversionDto> ConvertAsync(Guid employeeId, string month, (DateOnly From, DateOnly To) period, DateOnly today, CancellationToken cancellationToken)
    {
        var totals = (await overtime.CalculateAsync(employeeId, period.From, period.To, cancellationToken).ConfigureAwait(false)).Totals;
        var eligible = (await rules.ListAsync(x => x.TimeBankEligible, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Code, StringComparer.Ordinal);
        var written = new List<TimeBankEntry>();
        var credited = 0;
        var capped = 0;
        foreach (var total in totals)
        {
            if (!eligible.TryGetValue(total.RuleCode, out var rule))
            {
                continue;
            }

            var key = $"overtime:{month}:{rule.Code}";
            var target = (int)Math.Round(total.Minutes * (double)rule.TimeBankCreditPercent / 100d, MidpointRounding.AwayFromZero);
            var booked = (await entries.ListAsync(x => x.UserId == employeeId && x.SourceKey == key, cancellationToken).ConfigureAwait(false)).Sum(x => x.Minutes);

            // Only an increase is booked: a lower target after a correction of the records is fixed with a manual adjustment.
            var delta = target - booked;
            if (delta <= 0)
            {
                continue;
            }

            var room = await book.CapRoomAsync(employeeId, today, cancellationToken).ConfigureAwait(false);
            var allowed = room is null ? delta : Math.Min(delta, room.Value);
            capped += delta - allowed;
            if (allowed <= 0)
            {
                continue;
            }

            var expiry = await book.ExpiryForAsync(employeeId, today, cancellationToken).ConfigureAwait(false);
            var line = new TimeBankLine(employeeId, TimeBankEntryTypes.OvertimeCredit, allowed, today, expiry, key, delta - allowed);
            written.Add(await book.AppendAsync(line, cancellationToken).ConfigureAwait(false));
            credited += allowed;
        }

        return new TimeBankConversionDto(month, credited, capped, [.. written.Select(mapper.Map<TimeBankEntryDto>)]);
    }
}
