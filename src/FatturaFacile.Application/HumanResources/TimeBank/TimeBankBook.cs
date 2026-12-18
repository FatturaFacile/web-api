// <copyright file="TimeBankBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>
/// The time bank (banca ore): overtime of the eligible rules is converted into time off credit, time off taken is a debit, HR can
/// enter an opening balance and manual adjustments. The ledger is append-only and nothing is written into a closed month. Credits
/// expire after the months set on the time profile, the credit that expires first being consumed first, and the balance never
/// counts an expired credit. The cap of the profile limits the credits taken from overtime.
/// </summary>
/// <param name="entries">The ledger.</param>
/// <param name="profiles">The time profiles.</param>
/// <param name="periods">The closed months.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class TimeBankBook(
    IRepository<TimeBankEntry> entries,
    IRepository<TimeProfile> profiles,
    TimePeriods periods,
    TimeActors actors,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    private const string SystemName = "system";

    /// <summary>Gets today in the time zone of the company.</summary>
    public DateOnly Today => TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime);

    /// <summary>Reads the lines of the ledger of a user, oldest first.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<TimeBankEntry>> LedgerAsync(Guid userId, CancellationToken cancellationToken)
    {
        var all = await entries.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false);
        return [.. all.OrderBy(x => x.EffectiveDate).ThenBy(x => x.CreatedAt).ThenBy(x => x.Id)];
    }

    /// <summary>Works out the balance at a day: the ledger minus the credits that have expired and are not yet consumed.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="asOf">The day; today when it is null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance.</returns>
    public async Task<TimeBankBalanceDto> BalanceAsync(Guid userId, DateOnly? asOf, CancellationToken cancellationToken)
    {
        var day = asOf ?? Today;
        var ledger = await LedgerAsync(userId, cancellationToken).ConfigureAwait(false);
        var expired = 0;
        var expiring = new List<TimeBankExpiringDto>();
        foreach (var lot in Lots(ledger).Where(x => x.Remaining > 0 && x.ExpiresOn is not null))
        {
            if (lot.ExpiresOn < day)
            {
                expired += lot.Remaining;
            }
            else
            {
                expiring.Add(new TimeBankExpiringDto(lot.Remaining, lot.ExpiresOn!.Value));
            }
        }

        var profile = await ProfileAsync(userId, cancellationToken).ConfigureAwait(false);
        var total = ledger.Sum(x => x.Minutes);
        return new TimeBankBalanceDto
        {
            EmployeeId = userId,
            BalanceMinutes = total - expired,
            LedgerMinutes = total,
            ExpiredMinutes = expired,
            Expiring = [.. expiring.OrderBy(x => x.ExpiresOn)],
            CapMinutes = profile?.TimeBankCapMinutes,
            ExpiryMonths = profile?.TimeBankExpiryMonths,
        };
    }

    /// <summary>Sets the cap and the credit lifetime of a user on the time profile; none removes the limit.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="capMinutes">The most minutes the bank can hold.</param>
    /// <param name="expiryMonths">The months a credit stays usable.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task SaveSettingsAsync(Guid userId, int? capMinutes, int? expiryMonths, CancellationToken cancellationToken)
    {
        var profile = await ProfileAsync(userId, cancellationToken).ConfigureAwait(false);
        if (profile is null)
        {
            profile = new TimeProfile { UserId = userId, TimeBankCapMinutes = capMinutes, TimeBankExpiryMonths = expiryMonths };
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profile.TimeBankCapMinutes = capMinutes;
            profile.TimeBankExpiryMonths = expiryMonths;
            profiles.Update(profile);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Runs a write after checking that the month is open and after booking the expiry of the credits that have lapsed. The
    /// caller runs inside the transaction of its command.
    /// </summary>
    /// <typeparam name="T">The result.</typeparam>
    /// <param name="userId">The user.</param>
    /// <param name="date">The day the write counts from.</param>
    /// <param name="write">The write.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the write returned.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The month is closed.</exception>
    public Task<T> WriteAsync<T>(Guid userId, DateOnly date, Func<Task<T>> write, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(write);
        return WriteCoreAsync(userId, date, write, cancellationToken);
    }

    /// <summary>Appends a line to the ledger and saves it, so the next balance sees it.</summary>
    /// <param name="line">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<TimeBankEntry> AppendAsync(TimeBankLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return AppendCoreAsync(line, cancellationToken);
    }

    /// <summary>Tells how many minutes the cap still leaves room for.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="day">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The room, or none when the bank has no cap.</returns>
    public async Task<int?> CapRoomAsync(Guid userId, DateOnly day, CancellationToken cancellationToken)
    {
        var profile = await ProfileAsync(userId, cancellationToken).ConfigureAwait(false);
        if (profile?.TimeBankCapMinutes is not { } cap)
        {
            return null;
        }

        var balance = await BalanceAsync(userId, day, cancellationToken).ConfigureAwait(false);
        return Math.Max(0, cap - balance.BalanceMinutes);
    }

    /// <summary>Tells the last day a credit given on a day can be used.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="from">The day of the credit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The day, or none when credits never expire.</returns>
    public async Task<DateOnly?> ExpiryForAsync(Guid userId, DateOnly from, CancellationToken cancellationToken)
    {
        var profile = await ProfileAsync(userId, cancellationToken).ConfigureAwait(false);
        return profile?.TimeBankExpiryMonths is { } months ? from.AddMonths(months) : null;
    }

    private static List<Lot> Lots(IReadOnlyList<TimeBankEntry> ledger)
    {
        var lots = new List<Lot>();
        foreach (var entry in ledger)
        {
            if (entry.Minutes > 0)
            {
                lots.Add(new Lot(entry.Id, entry.Minutes, entry.ExpiresOn));
                continue;
            }

            var debit = -entry.Minutes;
            if (ExpiredLot(entry) is { } target)
            {
                _ = lots.Find(x => x.Id == target)?.Take(debit);
                continue;
            }

            foreach (var lot in lots.Select((value, index) => (value, index)).OrderBy(x => x.value.ExpiresOn ?? DateOnly.MaxValue).ThenBy(x => x.index).Select(x => x.value))
            {
                debit -= lot.Take(debit);
                if (debit == 0)
                {
                    break;
                }
            }
        }

        return lots;
    }

    private static Guid? ExpiredLot(TimeBankEntry entry)
    {
        if (!string.Equals(entry.EntryType, TimeBankEntryTypes.Expiry, StringComparison.Ordinal) || entry.SourceKey is not { } key)
        {
            return null;
        }

        var prefixed = key.StartsWith(TimeBankEntry.ExpiryKeyPrefix, StringComparison.Ordinal);
        return prefixed && Guid.TryParse(key[TimeBankEntry.ExpiryKeyPrefix.Length..], out var id) ? id : null;
    }

    private async Task<T> WriteCoreAsync<T>(Guid userId, DateOnly date, Func<Task<T>> write, CancellationToken cancellationToken)
    {
        await periods.AssertDayOpenAsync(date, cancellationToken).ConfigureAwait(false);
        await SettleExpiryAsync(userId, cancellationToken).ConfigureAwait(false);
        return await write().ConfigureAwait(false);
    }

    private async Task<TimeBankEntry> AppendCoreAsync(TimeBankLine line, CancellationToken cancellationToken)
    {
        var entry = new TimeBankEntry
        {
            UserId = line.UserId,
            EntryType = line.EntryType,
            Minutes = line.Minutes,
            EffectiveDate = line.Date,
            ExpiresOn = line.ExpiresOn,
            SourceKey = line.SourceKey,
            CappedMinutes = line.CappedMinutes,
            Reason = line.Reason,
            ActorId = line.BySystem ? null : actors.RequireUserId(),
            ActorName = line.BySystem ? SystemName : actors.ActorName,
        };
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entry;
    }

    private async Task<TimeProfile?> ProfileAsync(Guid userId, CancellationToken cancellationToken) =>
        (await profiles.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task SettleExpiryAsync(Guid userId, CancellationToken cancellationToken)
    {
        var today = Today;
        if (await periods.IsClosedAsync(today.Year, today.Month, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var ledger = await LedgerAsync(userId, cancellationToken).ConfigureAwait(false);
        foreach (var lot in Lots(ledger).Where(x => x.Remaining > 0 && x.ExpiresOn < today))
        {
            var key = TimeBankEntry.ExpiryKeyPrefix + lot.Id.ToString("D");
            _ = await AppendAsync(new TimeBankLine(userId, TimeBankEntryTypes.Expiry, -lot.Remaining, today, SourceKey: key, BySystem: true), cancellationToken).ConfigureAwait(false);
        }
    }

    private sealed class Lot(Guid id, int remaining, DateOnly? expiresOn)
    {
        public Guid Id { get; } = id;

        public int Remaining { get; private set; } = remaining;

        public DateOnly? ExpiresOn { get; } = expiresOn;

        public int Take(int minutes)
        {
            var taken = Math.Min(minutes, Remaining);
            Remaining -= taken;
            return taken;
        }
    }
}
