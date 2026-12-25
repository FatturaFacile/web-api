// <copyright file="HealthExpenseFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Constants of the Sistema TS data layer.</summary>
public static class HealthExpenseFormat
{
    /// <summary>The XSD was not verified and fiscal codes are not encrypted for the Sistema TS: the data must not be sent as it is.</summary>
    public const string Status = "unverified_data_layer";

    /// <summary>The first year of the Sistema TS data.</summary>
    public const int FirstYear = 2014;

    /// <summary>The last accepted year.</summary>
    public const int LastYear = 2100;
}
