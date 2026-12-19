// <copyright file="ChildAllowanceCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The kinds of family allowance a child can give right to.</summary>
public static class ChildAllowanceCategories
{
    /// <summary>The child allowance, up to 16 years.</summary>
    public const string Child = "child";

    /// <summary>The education allowance, 15 to 25 years in education.</summary>
    public const string Education = "education";

    /// <summary>No allowance.</summary>
    public const string None = "none";
}
