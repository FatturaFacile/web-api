// <copyright file="OaiReceiptQueueWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Receipts sent between 23:55 and 00:00 (Europe/Rome) reach the Agenzia delle Entrate after midnight.</summary>
public static class OaiReceiptQueueWindow
{
    private const string Zone = "Europe/Rome";

    private static readonly TimeOnly Start = new(23, 55);

    /// <summary>Describes the window at an instant.</summary>
    /// <param name="utcNow">The instant in UTC.</param>
    /// <returns>The window.</returns>
    public static OaiQueueWindowDto Describe(DateTime utcNow)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc), TimeZoneInfo.FindSystemTimeZoneById(Zone));
        return new OaiQueueWindowDto(TimeOnly.FromDateTime(local) >= Start, Zone, "23:55", "00:00");
    }
}
