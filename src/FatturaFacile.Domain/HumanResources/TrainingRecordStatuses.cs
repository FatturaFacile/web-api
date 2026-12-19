// <copyright file="TrainingRecordStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a training record.</summary>
public static class TrainingRecordStatuses
{
    /// <summary>The course was assigned to the employee.</summary>
    public const string Assigned = "assigned";

    /// <summary>The course was completed.</summary>
    public const string Completed = "completed";
}
