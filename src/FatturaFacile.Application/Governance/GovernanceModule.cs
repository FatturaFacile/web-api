// <copyright file="GovernanceModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>
/// The access module of governance, risk and compliance: every member reads and writes through the module, and the
/// handlers reserve the register and the library to managers and the management decisions to approvers.
/// </summary>
public static class GovernanceModule
{
    /// <summary>The module key.</summary>
    public const string Name = "governance";

    /// <summary>The module code on the audit ledger.</summary>
    public const string LedgerCode = "MODULE_42_GOVERNANCE";
}
