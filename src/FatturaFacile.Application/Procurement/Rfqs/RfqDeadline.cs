// <copyright file="RfqDeadline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The submission deadline rules shared by the RFQ commands.
/// </summary>
public static class RfqDeadline
{
    /// <summary>
    /// Normalizes a requested deadline (Laravel "parseDeadline"): a bare day (midnight) means the end of that day (23:59:59
    /// UTC), any other instant is kept.
    /// </summary>
    /// <param name="requested">The requested deadline (UTC).</param>
    /// <returns>The deadline instant (UTC).</returns>
    public static DateTime Normalize(DateTime requested)
    {
        var utc = DateTime.SpecifyKind(requested, DateTimeKind.Utc);
        return utc.TimeOfDay == TimeSpan.Zero ? utc.AddDays(1).AddSeconds(-1) : utc;
    }

    /// <summary>
    /// Resolves the deadline of a request: the submission deadline when sent, else the end of the legacy response day.
    /// </summary>
    /// <param name="submission">The submission deadline, if sent.</param>
    /// <param name="response">The legacy response deadline day, if sent.</param>
    /// <returns>The deadline instant (UTC), or <see langword="null"/> when neither is sent.</returns>
    public static DateTime? Resolve(DateTime? submission, DateOnly? response) =>
        submission is { } instant ? Normalize(instant) : response?.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);
}
