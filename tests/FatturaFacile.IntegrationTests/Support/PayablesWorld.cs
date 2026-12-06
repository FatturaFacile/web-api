// <copyright file="PayablesWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant with supplier invoices and the users that exercise the payables endpoints.
/// </summary>
/// <param name="Tenant">The tenant of the callers.</param>
/// <param name="Foreign">The other tenant.</param>
/// <param name="OwnerEmail">The owner who prepares and submits the runs.</param>
/// <param name="ApproverEmail">The second owner who approves them.</param>
/// <param name="AccountantEmail">The accountant (module write, no approval).</param>
/// <param name="DeniedEmail">The member denied the accounts payable module.</param>
/// <param name="ReaderEmail">The read-only accountant.</param>
/// <param name="Supplier">The supplier of the seeded invoices.</param>
public sealed record PayablesWorld(Guid Tenant, Guid Foreign, string OwnerEmail, string ApproverEmail, string AccountantEmail, string DeniedEmail, string ReaderEmail, Guid Supplier);
