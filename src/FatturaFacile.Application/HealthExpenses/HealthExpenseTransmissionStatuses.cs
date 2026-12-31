// <copyright file="HealthExpenseTransmissionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>The transmission states of a flagged expense. Nothing is transmitted to the Sistema TS by this API.</summary>
public static class HealthExpenseTransmissionStatuses
{
    /// <summary>Not transmitted yet.</summary>
    public const string Pending = "pending";

    /// <summary>The patient opposes the transmission.</summary>
    public const string Opposed = "opposed";
}
