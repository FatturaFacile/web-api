// <copyright file="ProcurementInputs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// Reads the loosely typed values of the procurement requests (shared by every procurement slice).
/// </summary>
public static class ProcurementInputs
{
    /// <summary>
    /// The format of a calendar day in a request ("date_format:Y-m-d").
    /// </summary>
    public const string DayFormat = "yyyy-MM-dd";

    /// <summary>
    /// Trims a text.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The trimmed text, or <see langword="null"/> when it is empty.</returns>
    public static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>
    /// Reads a calendar day written as "yyyy-MM-dd".
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The day, or <see langword="null"/> when the text is empty or not in the format.</returns>
    public static DateOnly? StrictDay(string? value) =>
        DateOnly.TryParseExact(value?.Trim(), DayFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>
    /// Reads a calendar day written in any common date format (the Laravel "date" rule).
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The day, or <see langword="null"/> when the text is empty or not a date.</returns>
    public static DateOnly? LooseDay(string? value) =>
        DateTime.TryParse(value?.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? DateOnly.FromDateTime(parsed) : null;

    /// <summary>
    /// Reads a whole number from a query value.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The number, or <see langword="null"/> when the text is empty or not a whole number.</returns>
    public static int? WholeNumber(string? value) =>
        int.TryParse(value?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>
    /// Determines whether a number has at most two decimal places (the Laravel "decimal:0,2" rule).
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns><see langword="true"/> when rounding to two decimals leaves the number unchanged.</returns>
    public static bool HasAtMostTwoDecimals(decimal value) => HasAtMostDecimals(value, 2);

    /// <summary>
    /// Determines whether a number has at most the given decimal places (the Laravel "decimal:0,N" rule).
    /// </summary>
    /// <param name="value">The number.</param>
    /// <param name="decimals">The most decimal places allowed.</param>
    /// <returns><see langword="true"/> when rounding to that many decimals leaves the number unchanged.</returns>
    public static bool HasAtMostDecimals(decimal value, int decimals) => decimal.Round(value, decimals, MidpointRounding.AwayFromZero) == value;

    /// <summary>
    /// Reads a decimal number written with a dot from a query value.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The number, or <see langword="null"/> when the text is empty or not a plain decimal number.</returns>
    public static decimal? DecimalNumber(string? value) =>
        decimal.TryParse(value?.Trim(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number) ? number : null;
}
