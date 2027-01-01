// <copyright file="ConsignmentRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// The fiscal and deadline rules of the consignment stock: Art. 6 co. 2 lett. d DPR 633/1972 and Art. 41-bis DL 331/1993 for
/// Italy and the EU, the Swiss Konsignationslager otherwise.
/// </summary>
public static class ConsignmentRules
{
    /// <summary>Days of the Italian statutory limit.</summary>
    public const int StatutoryMaxDays = 365;

    /// <summary>Days before the deadline when the light turns amber.</summary>
    public const int AmberDays = 30;

    /// <summary>Days before the deadline when the light turns red.</summary>
    public const int RedDays = 7;

    /// <summary>The jurisdiction of a company.</summary>
    /// <param name="companyCountry">The country of the company.</param>
    /// <returns>The jurisdiction.</returns>
    public static string JurisdictionFor(string? companyCountry) =>
        string.Equals(companyCountry, ConsignmentVocabulary.Switzerland, StringComparison.OrdinalIgnoreCase)
            ? ConsignmentVocabulary.Switzerland
            : ConsignmentVocabulary.ItalyEu;

    /// <summary>The date by which the goods must be invoiced or returned; Italy never grants more than a year.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="deliveryDate">The delivery date.</param>
    /// <param name="agreementMaxDays">The days of the agreement.</param>
    /// <returns>The deadline.</returns>
    public static DateOnly Deadline(string jurisdiction, DateOnly deliveryDate, int agreementMaxDays)
    {
        var days = Math.Max(1, agreementMaxDays);
        return deliveryDate.AddDays(IsSwiss(jurisdiction) ? days : Math.Min(days, StatutoryMaxDays));
    }

    /// <summary>Whether the deadline forces the invoice.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns>True for Italy and the EU.</returns>
    public static bool ExpiryInvoiceIsMandatory(string jurisdiction) => !IsSwiss(jurisdiction);

    /// <summary>The days left.</summary>
    /// <param name="today">Today.</param>
    /// <param name="deadline">The deadline.</param>
    /// <returns>The days, negative once passed.</returns>
    public static int DaysRemaining(DateOnly today, DateOnly deadline) => deadline.DayNumber - today.DayNumber;

    /// <summary>The traffic light of the days left.</summary>
    /// <param name="daysRemaining">The days left.</param>
    /// <returns>The light.</returns>
    public static string TrafficLight(int daysRemaining)
    {
        if (daysRemaining <= RedDays)
        {
            return ConsignmentVocabulary.Red;
        }

        return daysRemaining <= AmberDays ? ConsignmentVocabulary.Amber : ConsignmentVocabulary.Green;
    }

    /// <summary>The INTRA section of a movement: only an EU cross-border movement of the IT_EU rules has one.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="companyCountry">The country of the company.</param>
    /// <param name="partnerCountry">The country of the partner.</param>
    /// <returns>The section, or null.</returns>
    public static string? IntrastatSection(string jurisdiction, string direction, string? companyCountry, string? partnerCountry)
    {
        if (IsSwiss(jurisdiction) || !IsCrossBorderEu(companyCountry, partnerCountry))
        {
            return null;
        }

        return IsOutbound(direction) ? ConsignmentVocabulary.Intra1Sexies : ConsignmentVocabulary.Intra2Quinquies;
    }

    /// <summary>The key of the fiscal note of a register entry.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="movement">The movement type.</param>
    /// <returns>The key below "CONSIGNMENT.LEGAL.".</returns>
    public static string RegisterNoteKey(string jurisdiction, string direction, string movement)
    {
        var suffix = movement switch
        {
            ConsignmentVocabulary.Dispatch => IsOutbound(direction) ? "DISPATCH_OUT" : "RECEIPT_IN",
            ConsignmentVocabulary.Consumption => "CONSUMPTION",
            ConsignmentVocabulary.Return => "RETURN",
            _ => "EXPIRY",
        };
        return (IsSwiss(jurisdiction) ? ConsignmentVocabulary.Switzerland : ConsignmentVocabulary.ItalyEu) + "." + suffix;
    }

    /// <summary>Whether the direction is our goods at a customer.</summary>
    /// <param name="direction">The direction.</param>
    /// <returns>True for outbound.</returns>
    public static bool IsOutbound(string direction) => string.Equals(direction, ConsignmentVocabulary.Outbound, StringComparison.Ordinal);

    /// <summary>The quantity consumed according to a shelf count.</summary>
    /// <param name="openQuantity">The quantity on the books.</param>
    /// <param name="countedQuantity">The quantity counted.</param>
    /// <returns>The consumed quantity.</returns>
    public static decimal ShelfDifference(decimal openQuantity, decimal countedQuantity)
    {
        if (countedQuantity < 0m)
        {
            throw ConsignmentViolations.Rule("COUNT_NEGATIVE");
        }

        if (countedQuantity > openQuantity)
        {
            throw ConsignmentViolations.Rule("COUNT_EXCEEDS_OPEN_QUANTITY", ("counted", countedQuantity), ("open", openQuantity));
        }

        return openQuantity - countedQuantity;
    }

    private static bool IsSwiss(string jurisdiction) => string.Equals(jurisdiction, ConsignmentVocabulary.Switzerland, StringComparison.Ordinal);

    private static bool IsCrossBorderEu(string? companyCountry, string? partnerCountry) =>
        !string.IsNullOrWhiteSpace(companyCountry)
        && !string.IsNullOrWhiteSpace(partnerCountry)
        && DropshipVatSchemeResolver.IsEuMemberState(companyCountry)
        && DropshipVatSchemeResolver.IsEuMemberState(partnerCountry)
        && !string.Equals(companyCountry.Trim(), partnerCountry.Trim(), StringComparison.OrdinalIgnoreCase);
}
