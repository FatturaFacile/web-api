// <copyright file="SlotTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// A recurring time slot of the park (start, end, wristband colour, weekdays it runs).
/// </summary>
public sealed class SlotTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest stored time.</summary>
    public const int TimeMaxLength = 5;

    /// <summary>Longest wristband colour.</summary>
    public const int ColourMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="SlotTemplate"/> class.
    /// </summary>
    /// <param name="startTime">The start as "HH:mm".</param>
    /// <param name="endTime">The end as "HH:mm".</param>
    /// <param name="wristbandColor">The wristband colour.</param>
    public SlotTemplate(string startTime, string endTime, string wristbandColor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(startTime);
        ArgumentException.ThrowIfNullOrWhiteSpace(endTime);
        ArgumentException.ThrowIfNullOrWhiteSpace(wristbandColor);
        StartTime = startTime;
        EndTime = endTime;
        WristbandColor = wristbandColor;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the start as "HH:mm".</summary>
    public string StartTime { get; set; }

    /// <summary>Gets or sets the end as "HH:mm".</summary>
    public string EndTime { get; set; }

    /// <summary>Gets or sets the wristband colour.</summary>
    public string WristbandColor { get; set; }

    /// <summary>Gets or sets the ISO weekdays (1 = Monday) the slot runs, or <see langword="null"/> for every day.</summary>
    public IReadOnlyList<int>? Weekdays { get; set; }

    /// <summary>Gets or sets a value indicating whether the slot can be booked.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Gets the time range of the slot.</summary>
    /// <returns>The window.</returns>
    public SlotWindow Window() => SlotWindow.FromTimes(StartTime, EndTime);

    /// <summary>Tells whether the slot is bookable on a day: active and running that weekday.</summary>
    /// <param name="date">The day.</param>
    /// <returns><see langword="true"/> when it is open.</returns>
    public bool IsOpenOn(DateOnly date) =>
        IsActive && (Weekdays is null or { Count: 0 } || Weekdays.Contains(IsoWeekday(date)));

    private static int IsoWeekday(DateOnly date) => date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
}
