// <copyright file="CatalogWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The seeded rows of a catalog HTTP test: a tenant with an owner, a user denied the invoicing module and a read-only
/// accountant, plus a foreign tenant whose rows must stay invisible.
/// </summary>
/// <param name="Tenant">The tenant of the caller.</param>
/// <param name="Foreign">The other tenant.</param>
/// <param name="Owner">The owner user.</param>
/// <param name="OwnerEmail">The e-mail of the owner.</param>
/// <param name="DeniedEmail">The e-mail of the member denied the invoicing module.</param>
/// <param name="ReaderEmail">The e-mail of the read-only accountant.</param>
public sealed record CatalogWorld(Guid Tenant, Guid Foreign, Guid Owner, string OwnerEmail, string DeniedEmail, string ReaderEmail);
