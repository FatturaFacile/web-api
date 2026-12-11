// <copyright file="ReturnsWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The records the returns tests share.
/// </summary>
/// <param name="Tenant">The tenant.</param>
/// <param name="Foreign">Another tenant.</param>
/// <param name="OwnerEmail">The owner.</param>
/// <param name="ReaderEmail">A member that reads but does not write the returns.</param>
/// <param name="DeniedEmail">A member denied the returns module.</param>
/// <param name="Product">A product of the tenant.</param>
/// <param name="ForeignProduct">A product of the other tenant.</param>
/// <param name="Customer">A customer of the tenant.</param>
/// <param name="OtherCustomer">Another customer of the tenant.</param>
/// <param name="ForeignCustomer">A customer of the other tenant.</param>
/// <param name="Invoice">An invoice of the customer.</param>
public sealed record ReturnsWorld(
    Guid Tenant,
    Guid Foreign,
    string OwnerEmail,
    string ReaderEmail,
    string DeniedEmail,
    Guid Product,
    Guid ForeignProduct,
    Guid Customer,
    Guid OtherCustomer,
    Guid ForeignCustomer,
    Guid Invoice);
