// <copyright file="ExitReasonCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The reasons an employee leaves the company.</summary>
public static class ExitReasonCodes
{
    /// <summary>Resignation for a better offer.</summary>
    public const string ResignationBetterOffer = "resignation_better_offer";

    /// <summary>Resignation for a change of career.</summary>
    public const string ResignationCareerChange = "resignation_career_change";

    /// <summary>Resignation for a relocation.</summary>
    public const string ResignationRelocation = "resignation_relocation";

    /// <summary>Resignation for personal reasons.</summary>
    public const string ResignationPersonal = "resignation_personal";

    /// <summary>Dismissal for performance.</summary>
    public const string DismissalPerformance = "dismissal_performance";

    /// <summary>Dismissal for redundancy.</summary>
    public const string DismissalRedundancy = "dismissal_redundancy";

    /// <summary>Termination by mutual agreement.</summary>
    public const string MutualAgreement = "mutual_agreement";

    /// <summary>The fixed-term contract ended.</summary>
    public const string ContractEnd = "contract_end";

    /// <summary>Retirement.</summary>
    public const string Retirement = "retirement";

    /// <summary>Any other reason.</summary>
    public const string Other = "other";

    private static readonly string[] Voluntary = [ResignationBetterOffer, ResignationCareerChange, ResignationRelocation, ResignationPersonal];

    /// <summary>Gets every reason, in the order the API lists them.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        ResignationBetterOffer,
        ResignationCareerChange,
        ResignationRelocation,
        ResignationPersonal,
        DismissalPerformance,
        DismissalRedundancy,
        MutualAgreement,
        ContractEnd,
        Retirement,
        Other,
    ];

    /// <summary>Tells whether the employee chose to leave.</summary>
    /// <param name="code">The reason.</param>
    /// <returns><see langword="true"/> for a resignation.</returns>
    public static bool IsVoluntary(string code) => Voluntary.Contains(code);
}
