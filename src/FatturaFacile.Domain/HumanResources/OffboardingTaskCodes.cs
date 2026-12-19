// <copyright file="OffboardingTaskCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The codes of the tasks of an offboarding template; the code decides what a task means when an offboarding starts.</summary>
public static class OffboardingTaskCodes
{
    /// <summary>The return of an asset; repeated for each asset of the leaving employee.</summary>
    public const string AssetReturn = "asset_return";

    /// <summary>The revocation of the accesses.</summary>
    public const string AccessRevocation = "access_revocation";

    /// <summary>The exit interview.</summary>
    public const string ExitInterview = "exit_interview";

    /// <summary>The final settlement.</summary>
    public const string FinalSettlement = "final_settlement";

    /// <summary>Any other task.</summary>
    public const string Custom = "custom";

    /// <summary>Gets the codes.</summary>
    public static IReadOnlyList<string> All { get; } = [AssetReturn, AccessRevocation, ExitInterview, FinalSettlement, Custom];
}
