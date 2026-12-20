// <copyright file="ItalianPayrollCausalCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The attendance causal codes of the monthly work register (LUL).</summary>
public static class ItalianPayrollCausalCodes
{
    /// <summary>Gets every causal code: holidays, ROL leave, public holidays, sickness, maternity, injury, wage guarantee fund, overtime, night, Sunday and public holiday premiums, on-call and ordinary hours.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "FER", "ROL", "EXF", "MAL", "MAT", "INF", "CIG", "STR25", "STR50", "ORD", "NOT", "DOM", "FES", "REP",
    ];
}
