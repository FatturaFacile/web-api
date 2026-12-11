// <copyright file="WarrantyValidityCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Works out whether a warranty covers a claim on a date.
/// </summary>
public static class WarrantyValidityCalculator
{
    /// <summary>The reason of a void warranty.</summary>
    public const string Void = "void";

    /// <summary>The reason of a warranty that has not started.</summary>
    public const string NotStarted = "not_started";

    /// <summary>The reason of a warranty that has ended.</summary>
    public const string Expired = "expired";

    /// <summary>
    /// Checks the warranty on a date.
    /// </summary>
    /// <param name="warranty">The warranty.</param>
    /// <param name="on">The date of the claim.</param>
    /// <returns>The validity.</returns>
    public static WarrantyValidityDto Check(Warranty warranty, DateOnly on)
    {
        ArgumentNullException.ThrowIfNull(warranty);
        string? reason = null;
        if (warranty.IsVoid)
        {
            reason = Void;
        }
        else if (on < warranty.StartsOn)
        {
            reason = NotStarted;
        }
        else if (on > warranty.EndsOn)
        {
            reason = Expired;
        }

        return new WarrantyValidityDto(reason is null, reason, on, reason is null ? warranty.EndsOn.DayNumber - on.DayNumber : 0);
    }
}
