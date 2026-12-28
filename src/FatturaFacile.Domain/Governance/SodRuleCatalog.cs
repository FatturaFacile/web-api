// <copyright file="SodRuleCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The segregation of duties rules most companies start from; a company adopts them and then adjusts them.</summary>
public static class SodRuleCatalog
{
    /// <summary>Gets the standard rules.</summary>
    public static IReadOnlyList<SodRuleDefinition> All { get; } =
    [
        new("SOD-001", "Approve supplier bank details and release payments", "Whoever approves a change of supplier bank details must not release payments.", ["supplier_portal.bank_approve"], ["treasury.write"], GovSodSeverities.Block),
        new("SOD-002", "Maintain suppliers and release payments", "Creating suppliers and purchase orders together with releasing payments allows fictitious vendors to be paid.", ["procurement.write", "supplier_portal.write"], ["treasury.write"], GovSodSeverities.Warn),
        new("SOD-003", "Post journals and release payments", "Posting to the general ledger together with moving money hides misappropriation.", ["ledger.write", "gl.journals.post"], ["treasury.write"], GovSodSeverities.Warn),
        new("SOD-004", "Maintain employees and run payroll", "Whoever maintains the employee master data must not process the payroll.", ["hr.write"], ["payroll.write", "payroll.*"], GovSodSeverities.Block),
        new("SOD-005", "Adjust stock and approve governance decisions", "Whoever adjusts the inventory must not accept the related risks or verify the remediation.", ["inventory.write"], ["governance.approve"], GovSodSeverities.Warn),
    ];
}
