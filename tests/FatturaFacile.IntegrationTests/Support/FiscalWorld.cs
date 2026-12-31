// <copyright file="FiscalWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The tenant and users of a fiscal printer scenario.</summary>
/// <param name="Tenant">The tenant.</param>
/// <param name="OwnerEmail">The owner.</param>
/// <param name="ReaderEmail">A read-only accountant.</param>
/// <param name="DeniedEmail">A member with the module denied.</param>
/// <param name="ForeignEmail">The owner of another tenant.</param>
public sealed record FiscalWorld(Guid Tenant, string OwnerEmail, string ReaderEmail, string DeniedEmail, string ForeignEmail);
