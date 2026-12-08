// <copyright file="SdiWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant ready for SDI, with a customer and the accounts of the invoicing world.
/// </summary>
/// <param name="Tenant">The tenant.</param>
/// <param name="Foreign">Another tenant.</param>
/// <param name="OwnerEmail">The owner.</param>
/// <param name="DeniedEmail">A member without the invoicing module.</param>
/// <param name="ReaderEmail">A read only accountant.</param>
/// <param name="Customer">The customer with a complete billing address.</param>
public sealed record SdiWorld(Guid Tenant, Guid Foreign, string OwnerEmail, string DeniedEmail, string ReaderEmail, Guid Customer);
