// <copyright file="BillingLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>The limits of a drafted invoice or quote.</summary>
public static class BillingLimits
{
    /// <summary>The most lines.</summary>
    public const int Lines = 200;

    /// <summary>The longest description of a line.</summary>
    public const int DescriptionLength = 1000;

    /// <summary>The longest notes.</summary>
    public const int NotesLength = 2000;

    /// <summary>The longest document number.</summary>
    public const int NumberLength = 30;

    /// <summary>The longest payment term or validity.</summary>
    public const int TermDays = 365;

    /// <summary>The largest total a QR-bill can carry; quotes keep to it too.</summary>
    public const decimal MaximumTotal = 999_999_999.99m;
}
