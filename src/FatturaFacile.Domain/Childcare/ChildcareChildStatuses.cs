// <copyright file="ChildcareChildStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Childcare;

/// <summary>The statuses of a child.</summary>
public static class ChildcareChildStatuses
{
    /// <summary>The child attends.</summary>
    public const string Active = "active";

    /// <summary>The child left.</summary>
    public const string Left = "left";

    /// <summary>The child is on the waiting list.</summary>
    public const string Waiting = "waiting";
}
