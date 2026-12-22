// <copyright file="SelfInvoiceDeadlines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// The statutory transmission deadlines (Laravel "SelfInvoiceDeadlineMonitorService"): the 15th of the month after the tax point
/// for TD16 to TD19 and TD28, four months or thirty days for the regularization TD20.
/// </summary>
public static class SelfInvoiceDeadlines
{
    /// <summary>The trigger of a regularization of an invoice that is irregular: the file is due in thirty days.</summary>
    public const string Irregular30Days = "irregular_30_days";

    /// <summary>The trigger of a regularization of an invoice that was omitted: the file is due in four months.</summary>
    public const string Omitted4Months = "omitted_4_months";

    /// <summary>The trigger of a regularization chosen by the user.</summary>
    public const string Manual = "manual";

    /// <summary>The days before the deadline from which a self-invoice is due soon.</summary>
    public const int DueSoonDays = 5;

    private const int DeadlineDay = 15;
    private const int RegularizationMonths = 4;
    private const int RegularizationDays = 30;

    /// <summary>Gets the triggers of a regularization.</summary>
    public static IReadOnlyList<string> Triggers { get; } = [Omitted4Months, Irregular30Days, Manual];

    /// <summary>Computes the date by which the file has to be transmitted.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="integrationDate">The date of the integration.</param>
    /// <param name="operationDate">The date of the operation.</param>
    /// <param name="receiptDate">The date of the receipt of the supplier invoice.</param>
    /// <param name="regularizationTrigger">What triggers a regularization.</param>
    /// <returns>The deadline.</returns>
    public static DateOnly ComputeTransmissionDeadline(string documentType, DateOnly integrationDate, DateOnly? operationDate, DateOnly? receiptDate, string? regularizationTrigger)
    {
        if (string.Equals(documentType, SelfInvoiceDocumentTypes.Td20, StringComparison.Ordinal))
        {
            var start = operationDate ?? receiptDate ?? integrationDate;
            return string.Equals(regularizationTrigger, Irregular30Days, StringComparison.Ordinal)
                ? start.AddDays(RegularizationDays)
                : start.AddMonths(RegularizationMonths);
        }

        var taxPoint = (receiptDate ?? operationDate ?? integrationDate).AddMonths(1);
        return new DateOnly(taxPoint.Year, taxPoint.Month, DeadlineDay);
    }

    /// <summary>Tells how close a self-invoice is to its deadline.</summary>
    /// <param name="sdiStatus">The transmission status.</param>
    /// <param name="deadline">The deadline.</param>
    /// <param name="today">The current day.</param>
    /// <returns>The urgency, see <see cref="DeadlineUrgencies"/>.</returns>
    public static string ComputeUrgency(string sdiStatus, DateOnly deadline, DateOnly today)
    {
        if (string.Equals(sdiStatus, SdiTransmissionStatuses.SentToSdi, StringComparison.Ordinal) || string.Equals(sdiStatus, SdiTransmissionStatuses.DeliveredRc, StringComparison.Ordinal))
        {
            return DeadlineUrgencies.Transmitted;
        }

        if (deadline < today)
        {
            return DeadlineUrgencies.Overdue;
        }

        var daysLeft = deadline.DayNumber - today.DayNumber;
        var urgency = DeadlineUrgencies.Upcoming;
        if (daysLeft <= DueSoonDays)
        {
            urgency = DeadlineUrgencies.DueSoon;
        }

        return urgency;
    }

    /// <summary>Finds the next monthly deadline, the 15th.</summary>
    /// <param name="today">The current day.</param>
    /// <returns>The 15th of this month, or of the next one after the 15th.</returns>
    public static DateOnly NextMonthlyDeadline(DateOnly today)
    {
        var month = today.Day <= DeadlineDay ? today : today.AddMonths(1);
        return new DateOnly(month.Year, month.Month, DeadlineDay);
    }
}
