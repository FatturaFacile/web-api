// <copyright file="PosWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The tenant and users of a point of sale scenario.</summary>
/// <param name="Tenant">The tenant.</param>
/// <param name="Warehouse">The shop warehouse.</param>
/// <param name="OwnerEmail">The owner.</param>
/// <param name="ReaderEmail">A read-only accountant.</param>
/// <param name="DeniedEmail">A member with the module denied.</param>
/// <param name="ForeignEmail">The owner of another tenant.</param>
public sealed record PosWorld(Guid Tenant, Guid Warehouse, string OwnerEmail, string ReaderEmail, string DeniedEmail, string ForeignEmail);
