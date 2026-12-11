// <copyright file="ContractObligationFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// The legacy filters of the obligation list. They arrive as text and are checked by the validator, so that a wrong value answers
/// 422 like the legacy request.
/// </summary>
/// <param name="ContractKind">The kind of contract to keep: customer or supplier.</param>
/// <param name="ContractId">The contract to keep.</param>
/// <param name="Type">The kind of item to keep: obligation or milestone.</param>
/// <param name="Status">The state to keep: open, completed or waived.</param>
/// <param name="OwnerUserId">The owner to keep.</param>
/// <param name="DueWithinDays">Keeps the open items that fall due within this many days (0 to 3650).</param>
/// <param name="Overdue">Keeps the open items past their due day (true, false, 1 or 0).</param>
public sealed record ContractObligationFilter(
    string? ContractKind,
    string? ContractId,
    string? Type,
    string? Status,
    string? OwnerUserId,
    string? DueWithinDays,
    string? Overdue)
{
    /// <summary>The highest number of days of the due window.</summary>
    public const int MaxDueWithinDays = 3650;

    /// <summary>Gets the filter that keeps everything.</summary>
    public static ContractObligationFilter None { get; } = new(ContractKind: null, ContractId: null, Type: null, Status: null, OwnerUserId: null, DueWithinDays: null, Overdue: null);

    /// <summary>Reads a legacy boolean: true, false, 1 or 0.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The value, or null when the text is not a boolean.</returns>
    public static bool? ParseSwitch(string? value) => value switch
    {
        "true" or "1" => true,
        "false" or "0" => false,
        _ => null,
    };

    /// <summary>Parses the contract, which the validator checked.</summary>
    /// <returns>The contract, or null.</returns>
    public Guid? ContractGuid() => Guid.TryParse(ContractId, out var id) ? id : null;

    /// <summary>Parses the owner, which the validator checked.</summary>
    /// <returns>The owner, or null.</returns>
    public Guid? OwnerGuid() => Guid.TryParse(OwnerUserId, out var id) ? id : null;

    /// <summary>Parses the due window, which the validator checked.</summary>
    /// <returns>The number of days, or null.</returns>
    public int? DueDays() => int.TryParse(DueWithinDays, NumberStyles.None, CultureInfo.InvariantCulture, out var days) ? days : null;

    /// <summary>Parses the overdue switch, which the validator checked.</summary>
    /// <returns>True when only the overdue items are kept.</returns>
    public bool OverdueOnly() => ParseSwitch(Overdue) == true;
}
