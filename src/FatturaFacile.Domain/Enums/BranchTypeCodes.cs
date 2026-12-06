// <copyright file="BranchTypeCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Enums;

/// <summary>
/// The persisted codes of <see cref="BranchType"/>, identical to the Laravel enum values.
/// </summary>
public static class BranchTypeCodes
{
    /// <summary>
    /// The code of <see cref="BranchType.Headquarters"/>.
    /// </summary>
    public const string Headquarters = "Headquarters_SedeLegale";

    /// <summary>
    /// The code of <see cref="BranchType.RegisteredBranch"/>.
    /// </summary>
    public const string RegisteredBranch = "RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA";

    /// <summary>
    /// The code of <see cref="BranchType.RetailStore"/>.
    /// </summary>
    public const string RetailStore = "RetailStore";

    /// <summary>
    /// The code of <see cref="BranchType.WarehouseHub"/>.
    /// </summary>
    public const string WarehouseHub = "WarehouseHub";

    /// <summary>
    /// Converts a branch type to its persisted code.
    /// </summary>
    /// <param name="type">The branch type.</param>
    /// <returns>The code.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not a defined branch type.</exception>
    public static string ToCode(BranchType type) => type switch
    {
        BranchType.Headquarters => Headquarters,
        BranchType.RegisteredBranch => RegisteredBranch,
        BranchType.RetailStore => RetailStore,
        BranchType.WarehouseHub => WarehouseHub,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, message: null),
    };

    /// <summary>
    /// Converts a persisted code to the branch type.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns>The branch type.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The code is unknown.</exception>
    public static BranchType FromCode(string code) => code switch
    {
        Headquarters => BranchType.Headquarters,
        RegisteredBranch => BranchType.RegisteredBranch,
        RetailStore => BranchType.RetailStore,
        WarehouseHub => BranchType.WarehouseHub,
        _ => throw new ArgumentOutOfRangeException(nameof(code), code, message: null),
    };
}
