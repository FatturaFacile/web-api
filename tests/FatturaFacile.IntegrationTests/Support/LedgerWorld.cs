// <copyright file="LedgerWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant and the users that exercise the general ledger endpoints.
/// </summary>
/// <param name="Tenant">The tenant of the callers.</param>
/// <param name="Foreign">The other tenant.</param>
/// <param name="OwnerEmail">The owner of the tenant.</param>
/// <param name="ReaderEmail">The read-only accountant.</param>
/// <param name="DeniedEmail">The accountant denied the ledger module.</param>
public sealed record LedgerWorld(Guid Tenant, Guid Foreign, string OwnerEmail, string ReaderEmail, string DeniedEmail);
