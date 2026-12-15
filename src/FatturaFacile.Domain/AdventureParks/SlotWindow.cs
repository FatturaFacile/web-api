// <copyright file="SlotWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// Time range of a slot inside one day, in minutes since midnight. The buffer (fitting and return of the harnesses) widens the
/// range of the slot being booked when it is compared with the slots already sold.
/// </summary>
public sealed record SlotWindow
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SlotWindow"/> class.
    /// </summary>
    /// <param name="startMinutes">Minutes from midnight to the start.</param>
    /// <param name="endMinutes">Minutes from midnight to the end.</param>
    /// <exception cref="ArgumentException">The slot does not end after it starts.</exception>
    public SlotWindow(int startMinutes, int endMinutes)
    {
        if (endMinutes <= startMinutes)
        {
            throw new ArgumentException("A slot must end after it starts.", nameof(endMinutes));
        }

        StartMinutes = startMinutes;
        EndMinutes = endMinutes;
    }

    /// <summary>Gets the minutes from midnight to the start.</summary>
    public int StartMinutes { get; }

    /// <summary>Gets the minutes from midnight to the end.</summary>
    public int EndMinutes { get; }

    /// <summary>Gets the length of the slot.</summary>
    public int DurationMinutes => EndMinutes - StartMinutes;

    /// <summary>Builds a window from two "HH:mm" times.</summary>
    /// <param name="start">The start.</param>
    /// <param name="end">The end.</param>
    /// <returns>The window.</returns>
    public static SlotWindow FromTimes(string start, string end) => new(ToMinutes(start), ToMinutes(end));

    /// <summary>Tells whether a text is a time as "HH:mm" (00:00 to 23:59).</summary>
    /// <param name="time">The text.</param>
    /// <returns><see langword="true"/> when it is a valid time.</returns>
    public static bool IsValidTime(string? time)
    {
        if (time is null || time.Length != 5 || time[2] != ':')
        {
            return false;
        }

        var hasHours = int.TryParse(time.AsSpan(0, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var hours);
        var hasMinutes = int.TryParse(time.AsSpan(3, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var minutes);
        return hasHours && hasMinutes && hours < 24 && minutes < 60;
    }

    /// <summary>Converts an "HH:mm" time (extra characters after the minutes are ignored) to minutes from midnight.</summary>
    /// <param name="time">The time.</param>
    /// <returns>The minutes.</returns>
    public static int ToMinutes(string time)
    {
        ArgumentNullException.ThrowIfNull(time);
        var parts = time.Length > 5 ? time[..5].Split(':') : time.Split(':');
        return (int.Parse(parts[0], CultureInfo.InvariantCulture) * 60) + int.Parse(parts[1], CultureInfo.InvariantCulture);
    }

    /// <summary>Tells whether another window falls inside [start - buffer, end + buffer] of this one, so the harnesses of both are out at once.</summary>
    /// <param name="other">The other window.</param>
    /// <param name="bufferMinutes">The buffer.</param>
    /// <returns><see langword="true"/> when they overlap.</returns>
    public bool OverlapsWithBuffer(SlotWindow other, int bufferMinutes)
    {
        ArgumentNullException.ThrowIfNull(other);
        return other.StartMinutes < EndMinutes + bufferMinutes && other.EndMinutes > StartMinutes - bufferMinutes;
    }
}
