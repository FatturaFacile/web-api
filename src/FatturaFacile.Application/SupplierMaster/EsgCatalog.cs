// <copyright file="EsgCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The global qualification questionnaire (Laravel "SupplierMasterReferenceSeeder"): no route edits it, so it is code.</summary>
public static class EsgCatalog
{
    /// <summary>The code of the questionnaire.</summary>
    public const string Code = "supplier_qualification";

    /// <summary>The version of the questionnaire.</summary>
    public const int Version = 1;

    /// <summary>The translation key of the title.</summary>
    public const string TitleKey = "supplier_master.esg.questionnaire.supplier_qualification";

    private static readonly EsgOption[] Levels = [new("none", 0m), new("partial", 50m), new("full", 100m)];

    /// <summary>Gets the stable identifier of the questionnaire.</summary>
    public static Guid Id { get; } = Key(0);

    /// <summary>Gets the questions in their order.</summary>
    public static IReadOnlyList<EsgQuestion> Questions { get; } =
    [
        Question(1, "e_iso14001", "boolean", 2m) with { RequiresEvidence = true },
        Question(2, "e_energy_policy", "single_choice", 1.5m) with { Options = Levels },
        Question(3, "e_waste_recycling_rate", "numeric", 1m) with { IsRequired = false, NumericRules = new EsgNumericRules(0m, 100m, HigherIsBetter: true) },
        Question(4, "e_carbon_reporting", "boolean", 1m) with { IsRequired = false },
        Question(5, "s_code_of_conduct", "boolean", 1.5m) with { RequiresEvidence = true },
        Question(6, "s_iso45001", "boolean", 2m) with { RequiresEvidence = true },
        Question(7, "s_accident_rate", "numeric", 1m) with { IsRequired = false, NumericRules = new EsgNumericRules(0m, 20m, HigherIsBetter: false) },
        Question(8, "s_fair_wages", "single_choice", 1.5m) with { Options = Levels },
        Question(9, "s_forced_labour_policy", "boolean", 2m),
        Question(10, "g_anti_corruption", "boolean", 2m),
        Question(11, "g_data_protection", "boolean", 1.5m),
        Question(12, "g_ownership_transparency", "single_choice", 1m) with { Options = [new("opaque", 0m), new("known_owners", 70m), new("public_register", 100m)] },
        Question(13, "g_whistleblowing", "boolean", 1m) with { IsRequired = false },
        Question(14, "c_tax_compliance", "file", 2m) with { RequiresEvidence = true },
        Question(15, "c_social_security", "boolean", 2m),
        Question(16, "c_insurance", "boolean", 1.5m) with { RequiresEvidence = true },
        Question(17, "c_financial_stability", "single_choice", 1.5m) with { Options = [new("unstable", 0m), new("stable", 70m), new("strong", 100m)] },
        Question(18, "c_subcontractor_vetting", "multiple_choice", 1m) with { IsRequired = false, Options = [new("audit", 40m), new("contract_clauses", 30m), new("certifications", 30m)] },
    ];

    private static EsgQuestion Question(int number, string code, string type, decimal weight) =>
        new(Key((byte)number), code, char.ToUpperInvariant(code[0]).ToString(), type, weight, IsRequired: true, RequiresEvidence: false, Options: null, NumericRules: null);

    private static Guid Key(byte number) => new(0x6f4c1a52, 0x7d1e, 0x4b0a, 0x9c, 0x55, 0, 0, 0, 0, 0, number);
}
