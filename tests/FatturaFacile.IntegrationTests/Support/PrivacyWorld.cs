// <copyright file="PrivacyWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The tenants and users of a privacy governance test.
/// </summary>
/// <param name="Tenant">The tenant of the caller.</param>
/// <param name="Foreign">The other tenant.</param>
/// <param name="OwnerEmail">The e-mail of the owner.</param>
/// <param name="DeniedEmail">The e-mail of the member denied the system module.</param>
/// <param name="ReaderEmail">The e-mail of the read-only accountant.</param>
/// <param name="ForeignOwnerEmail">The e-mail of the owner of the other tenant.</param>
public sealed record PrivacyWorld(Guid Tenant, Guid Foreign, string OwnerEmail, string DeniedEmail, string ReaderEmail, string ForeignOwnerEmail);
