// <copyright file="DeadlineUrgencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Esterometro;

/// <summary>How close a self-invoice is to the statutory transmission deadline (Laravel "DeadlineUrgency").</summary>
public static class DeadlineUrgencies
{
    /// <summary>The deadline passed and the file was not transmitted.</summary>
    public const string Overdue = "OVERDUE";

    /// <summary>The deadline is within five days.</summary>
    public const string DueSoon = "DUE_SOON";

    /// <summary>The deadline is further away.</summary>
    public const string Upcoming = "UPCOMING";

    /// <summary>The file was transmitted.</summary>
    public const string Transmitted = "TRANSMITTED";
}
