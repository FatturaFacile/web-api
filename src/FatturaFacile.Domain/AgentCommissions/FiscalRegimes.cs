// <copyright file="FiscalRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The fiscal regimes of the commissions of an agent.
/// </summary>
public static class FiscalRegimes
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 30;

    /// <summary>Italian agent with Enasarco contributions.</summary>
    public const string Enasarco = "enasarco";

    /// <summary>Italian collective economic agreement.</summary>
    public const string Aec = "aec";

    /// <summary>Swiss agent paid directly, without Italian contributions.</summary>
    public const string SwissDirect = "swiss_direct";

    /// <summary>No contribution or withholding engine.</summary>
    public const string None = "none";

    /// <summary>Gets every regime.</summary>
    public static IReadOnlyList<string> All { get; } = [Enasarco, Aec, SwissDirect, None];
}
