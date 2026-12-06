// <copyright file="PayableRuleLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The size limits of the payables request rules.
/// </summary>
public static class PayableRuleLimits
{
    /// <summary>The shortest reason of a hold or of a decision.</summary>
    public const int ReasonMinLength = 3;

    /// <summary>The longest reason of a hold or of a decision.</summary>
    public const int ReasonMaxLength = 1000;

    /// <summary>The most identifiers a tick list of a batch can hold.</summary>
    public const int MaxTicked = 2000;

    /// <summary>The highest cash discount percentage of a document.</summary>
    public const decimal SkontoMaxPercentage = 100m;

    /// <summary>The most days a cash discount of a document can last.</summary>
    public const int SkontoMaxDays = 365;

    /// <summary>The most suppliers a payment run can be restricted to.</summary>
    public const int MaxSuppliers = 500;

    /// <summary>The longest notes of a payment run or of an agreement.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The longest payment clause.</summary>
    public const int ClauseMaxLength = 255;

    /// <summary>The longest reference of an agreement.</summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>The most days of a net payment term.</summary>
    public const int NetDaysMax = 730;
}
