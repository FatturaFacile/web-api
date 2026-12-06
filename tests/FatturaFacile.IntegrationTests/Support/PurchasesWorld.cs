// <copyright file="PurchasesWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The seeded rows of a purchases HTTP test: a tenant with a VAT number, its owner, one user per denied module and a
/// read-only accountant, a supplier, plus a foreign tenant whose rows must stay invisible.
/// </summary>
/// <param name="Tenant">The tenant of the caller.</param>
/// <param name="Foreign">The other tenant.</param>
/// <param name="Owner">The owner user.</param>
/// <param name="OwnerEmail">The e-mail of the owner.</param>
/// <param name="DeniedProcurementEmail">The member denied the procurement module.</param>
/// <param name="DeniedLedgerEmail">The member denied the ledger module.</param>
/// <param name="DeniedTreasuryEmail">The member denied the treasury module.</param>
/// <param name="ReaderEmail">The read-only accountant.</param>
/// <param name="MemberEmail">A plain member, who may use procurement but not the ledger or the treasury.</param>
/// <param name="Supplier">A supplier contact of the tenant.</param>
/// <param name="VatNumber">The VAT number of the tenant, without country prefix.</param>
public sealed record PurchasesWorld(
    Guid Tenant,
    Guid Foreign,
    Guid Owner,
    string OwnerEmail,
    string DeniedProcurementEmail,
    string DeniedLedgerEmail,
    string DeniedTreasuryEmail,
    string ReaderEmail,
    string MemberEmail,
    Guid Supplier,
    string VatNumber);
