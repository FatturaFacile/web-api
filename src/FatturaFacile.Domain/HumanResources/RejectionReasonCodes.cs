// <copyright file="RejectionReasonCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The reasons for which a candidate is rejected.</summary>
public static class RejectionReasonCodes
{
    /// <summary>The candidate is not qualified.</summary>
    public const string NotQualified = "not_qualified";

    /// <summary>The salary expectations do not match.</summary>
    public const string SalaryMismatch = "salary_mismatch";

    /// <summary>The position was filled by someone else.</summary>
    public const string PositionFilled = "position_filled";

    /// <summary>The candidate withdrew.</summary>
    public const string Withdrawn = "withdrawn";

    /// <summary>The candidate did not show up.</summary>
    public const string NoShow = "no_show";

    /// <summary>The candidate does not fit the culture of the company.</summary>
    public const string CultureFit = "culture_fit";

    /// <summary>Any other reason.</summary>
    public const string Other = "other";

    /// <summary>Gets every reason code.</summary>
    public static IReadOnlyList<string> All { get; } = [NotQualified, SalaryMismatch, PositionFilled, Withdrawn, NoShow, CultureFit, Other];
}
