// <copyright file="ContractPartyRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// The roles a party can hold on a contract (Laravel "ContractParty::Roles").
/// </summary>
public static class ContractPartyRoles
{
    /// <summary>Gets every role.</summary>
    public static IReadOnlyList<string> All { get; } = ["signatory", "guarantor", "subcontractor", "witness", "beneficiary", "representative", "other"];
}
