// <copyright file="AssociationFeeAssigner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Turns a fee plan into what one member owes: family discount and calendar of instalments.</summary>
/// <param name="assignments">The fee assignments.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="discounts">The family discounts.</param>
/// <param name="members">The members.</param>
/// <param name="guardianships">The guardianships.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class AssociationFeeAssigner(
    IRepository<AssociationFeeAssignment> assignments,
    IRepository<AssociationFeeInstalment> instalments,
    IRepository<AssociationFamilyDiscount> discounts,
    IRepository<AssociationMember> members,
    IRepository<AssociationGuardianship> guardianships,
    ISecretProtector protector,
    TimeProvider timeProvider)
{
    /// <summary>Computes the months between two due dates of a frequency.</summary>
    /// <param name="frequency">The billing frequency.</param>
    /// <returns>The months, or <see langword="null"/> when the frequency has no calendar.</returns>
    public static int? MonthsOf(string frequency) => frequency switch
    {
        "monthly" => 1,
        "bimonthly" => 2,
        "quarterly" => 3,
        "four_monthly" => 4,
        "half_yearly" => 6,
        "annual" => 12,
        _ => null,
    };

    /// <summary>Splits an amount in equal parts; the cents that do not divide go to the last part.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="parts">The number of parts.</param>
    /// <returns>The parts.</returns>
    public static IReadOnlyList<decimal> Split(decimal amount, int parts)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(parts);
        var share = Math.Floor(amount / parts * 100m) / 100m;
        var result = Enumerable.Repeat(share, parts).ToArray();
        result[parts - 1] = amount - (share * (parts - 1));
        return result;
    }

    /// <summary>Assigns a plan to a member. The caller saves the changes.</summary>
    /// <param name="member">The member.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="membershipId">The membership the fee belongs to.</param>
    /// <param name="startsOn">The first day.</param>
    /// <param name="endsOn">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assignment.</returns>
    public Task<AssociationFeeAssignment> AssignAsync(
        AssociationMember member,
        AssociationFeePlan plan,
        Guid? membershipId,
        DateOnly startsOn,
        DateOnly endsOn,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(plan);
        return AssignCoreAsync(member, plan, membershipId, startsOn, endsOn, new AssociationFeeOverrides(), cancellationToken);
    }

    /// <summary>Assigns a plan to a member with the choices of the staff. The caller saves the changes.</summary>
    /// <param name="member">The member.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="membershipId">The membership the fee belongs to.</param>
    /// <param name="startsOn">The first day.</param>
    /// <param name="endsOn">The last day.</param>
    /// <param name="overrides">The choices of the staff.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assignment.</returns>
    public Task<AssociationFeeAssignment> AssignAsync(
        AssociationMember member,
        AssociationFeePlan plan,
        Guid? membershipId,
        DateOnly startsOn,
        DateOnly endsOn,
        AssociationFeeOverrides overrides,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(overrides);
        return AssignCoreAsync(member, plan, membershipId, startsOn, endsOn, overrides, cancellationToken);
    }

    /// <summary>What a plan would cost a member for a period, without creating anything.</summary>
    /// <param name="member">The member.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="startsOn">The first day.</param>
    /// <param name="endsOn">The last day.</param>
    /// <param name="extraPaying">The people of the same family charged before and not assigned yet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals of the period.</returns>
    public Task<AssociationFeeQuote> QuoteAsync(
        AssociationMember member,
        AssociationFeePlan plan,
        DateOnly startsOn,
        DateOnly endsOn,
        int extraPaying,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(plan);
        return QuoteCoreAsync(member, plan, startsOn, endsOn, extraPaying, cancellationToken);
    }

    /// <summary>Charges a single amount without a plan, such as a ticket. The caller saves the changes.</summary>
    /// <param name="member">The member.</param>
    /// <param name="description">What is charged.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="dueOn">The due date.</param>
    /// <param name="courseId">The course.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assignment.</returns>
    public Task<AssociationFeeAssignment> ChargeAsync(
        AssociationMember member,
        string description,
        decimal amount,
        DateOnly dueOn,
        Guid? courseId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(member);
        return ChargeCoreAsync(member, description, amount, dueOn, courseId, cancellationToken);
    }

    private static int PeriodCount(AssociationFeePlan plan, DateOnly startsOn, DateOnly endsOn)
    {
        if (MonthsOf(plan.Frequency) is not { } months)
        {
            return 1;
        }

        var count = 0;
        while (startsOn.AddMonths(count * months) <= endsOn)
        {
            count++;
        }

        return count;
    }

    private static IReadOnlyList<(DateOnly DueOn, decimal Amount)> Schedule(AssociationFeePlan plan, DateOnly startsOn, DateOnly endsOn, decimal unit)
    {
        if (plan.Instalments is { } parts and > 1)
        {
            var total = unit * Math.Max(1, PeriodCount(plan, startsOn, endsOn));
            return [.. Split(total, parts).Select((amount, index) => (startsOn.AddMonths(index), amount))];
        }

        if (MonthsOf(plan.Frequency) is not { } months)
        {
            return [(startsOn, unit)];
        }

        List<(DateOnly DueOn, decimal Amount)> schedule = [];
        for (var index = 0; startsOn.AddMonths(index * months) <= endsOn; index++)
        {
            schedule.Add((startsOn.AddMonths(index * months), unit));
        }

        return schedule;
    }

    private async Task<AssociationFeeAssignment> AssignCoreAsync(
        AssociationMember member,
        AssociationFeePlan plan,
        Guid? membershipId,
        DateOnly startsOn,
        DateOnly endsOn,
        AssociationFeeOverrides overrides,
        CancellationToken cancellationToken)
    {
        var discount = overrides.ApplyFamilyDiscount ? await FamilyDiscountAsync(member, plan, 0, cancellationToken).ConfigureAwait(false) : null;
        var reduction = discount is null ? 0m : Math.Round(plan.Amount * discount.Percentage / 100m, 2, MidpointRounding.AwayFromZero);
        var unit = plan.Amount - reduction;
        var perAttendance = string.Equals(plan.Frequency, AssociationFeePlan.PerAttendanceFrequency, StringComparison.Ordinal) && plan.LessonsIncluded is null;
        var schedule = perAttendance ? [] : Schedule(plan, startsOn, endsOn, unit);
        var periods = Math.Max(1, PeriodCount(plan, startsOn, endsOn));

        var assignment = new AssociationFeeAssignment
        {
            MemberId = member.Id,
            FeePlanId = plan.Id,
            PayerContactId = overrides.PayerContactId ?? await PayerContactAsync(member, cancellationToken).ConfigureAwait(false),
            CourseId = overrides.CourseId,
            MembershipId = membershipId,
            FamilyDiscountId = discount?.Id,
            Description = plan.Name,
            StartsOn = startsOn,
            EndsOn = endsOn,
            GrossAmount = perAttendance ? 0m : plan.Amount * periods,
            DiscountAmount = perAttendance ? 0m : reduction * periods,
            NetAmount = schedule.Sum(s => s.Amount),
            PerAttendanceAmount = perAttendance ? unit : null,
            LessonsTotal = plan.LessonsIncluded,
            LessonsRemaining = plan.LessonsIncluded,
        };
        await assignments.AddAsync(assignment, cancellationToken).ConfigureAwait(false);

        var sequence = 0;
        foreach (var (dueOn, amount) in schedule)
        {
            sequence++;
            await instalments.AddAsync(
                new AssociationFeeInstalment { FeeAssignmentId = assignment.Id, Sequence = sequence, DueOn = dueOn, Amount = amount },
                cancellationToken).ConfigureAwait(false);
        }

        return assignment;
    }

    private async Task<AssociationFeeQuote> QuoteCoreAsync(
        AssociationMember member,
        AssociationFeePlan plan,
        DateOnly startsOn,
        DateOnly endsOn,
        int extraPaying,
        CancellationToken cancellationToken)
    {
        var discount = await FamilyDiscountAsync(member, plan, extraPaying, cancellationToken).ConfigureAwait(false);
        var reduction = discount is null ? 0m : Math.Round(plan.Amount * discount.Percentage / 100m, 2, MidpointRounding.AwayFromZero);
        var periods = Math.Max(1, PeriodCount(plan, startsOn, endsOn));
        return new AssociationFeeQuote(plan.Amount * periods, reduction * periods, (plan.Amount - reduction) * periods);
    }

    private async Task<AssociationFeeAssignment> ChargeCoreAsync(
        AssociationMember member,
        string description,
        decimal amount,
        DateOnly dueOn,
        Guid? courseId,
        CancellationToken cancellationToken)
    {
        var assignment = new AssociationFeeAssignment
        {
            MemberId = member.Id,
            PayerContactId = await PayerContactAsync(member, cancellationToken).ConfigureAwait(false),
            CourseId = courseId,
            Description = description,
            StartsOn = dueOn,
            GrossAmount = amount,
            NetAmount = amount,
        };
        await assignments.AddAsync(assignment, cancellationToken).ConfigureAwait(false);
        await instalments.AddAsync(
            new AssociationFeeInstalment { FeeAssignmentId = assignment.Id, Sequence = 1, DueOn = dueOn, Amount = amount },
            cancellationToken).ConfigureAwait(false);
        return assignment;
    }

    private async Task<Guid> PayerContactAsync(AssociationMember member, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        if (!member.IsMinor(protector, today))
        {
            return member.ContactId;
        }

        var links = await guardianships.ListAsync(g => g.MinorMemberId == member.Id, cancellationToken).ConfigureAwait(false);
        var primary = links.Where(g => g.IsActiveOn(today)).OrderByDescending(g => g.IsPrimary).FirstOrDefault();
        return primary?.GuardianContactId ?? member.ContactId;
    }

    private async Task<AssociationFamilyDiscount?> FamilyDiscountAsync(AssociationMember member, AssociationFeePlan plan, int extraPaying, CancellationToken cancellationToken)
    {
        if (member.FamilyId is not { } familyId)
        {
            return null;
        }

        var relatives = await members.ListAsync(m => m.FamilyId == familyId && m.Id != member.Id, cancellationToken).ConfigureAwait(false);
        var relativeIds = relatives.Select(m => m.Id).ToHashSet();
        var paying = await assignments.ListAsync(
            a => a.FeePlanId == plan.Id && a.Status == AssociationFeeAssignment.ActiveStatus && relativeIds.Contains(a.MemberId),
            cancellationToken).ConfigureAwait(false);
        var position = paying.Select(a => a.MemberId).Distinct().Count() + extraPaying + 1;
        var active = await discounts.ListAsync(d => d.IsActive && d.FromPosition <= position, cancellationToken).ConfigureAwait(false);
        return active.OrderByDescending(d => d.FromPosition).FirstOrDefault();
    }
}
