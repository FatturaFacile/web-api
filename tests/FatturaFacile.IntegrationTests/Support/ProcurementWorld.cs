// <copyright file="ProcurementWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant and the users that exercise the procurement endpoints.
/// </summary>
/// <param name="Tenant">The tenant of the callers.</param>
/// <param name="Foreign">The other tenant.</param>
/// <param name="OwnerEmail">The owner of the tenant.</param>
/// <param name="DeniedEmail">The member denied the procurement module.</param>
/// <param name="ReaderEmail">The read-only accountant.</param>
/// <param name="LedgerDeniedEmail">The accountant denied the ledger module.</param>
public sealed record ProcurementWorld(Guid Tenant, Guid Foreign, string OwnerEmail, string DeniedEmail, string ReaderEmail, string LedgerDeniedEmail);
