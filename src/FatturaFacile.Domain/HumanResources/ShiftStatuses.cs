// <copyright file="ShiftStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a planned shift.</summary>
public static class ShiftStatuses
{
    /// <summary>The shift is a draft, only the planners see it.</summary>
    public const string Draft = "draft";

    /// <summary>The shift is published, the employee sees it.</summary>
    public const string Published = "published";
}
