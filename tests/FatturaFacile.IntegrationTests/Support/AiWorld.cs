// <copyright file="AiWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A company with the people of the AI cognitive tests and a foreign company.
/// </summary>
/// <param name="Tenant">The company.</param>
/// <param name="Foreign">The foreign company.</param>
/// <param name="OwnerEmail">The owner, who administers and reviews.</param>
/// <param name="SalesEmail">A sales manager, who reviews but does not administer.</param>
/// <param name="ReaderEmail">A read-only accountant.</param>
/// <param name="MemberEmail">A member without access to the module.</param>
/// <param name="DeniedEmail">A sales manager whose review access is denied.</param>
/// <param name="ForeignOwnerEmail">The owner of the foreign company.</param>
public sealed record AiWorld(
    Guid Tenant,
    Guid Foreign,
    string OwnerEmail,
    string SalesEmail,
    string ReaderEmail,
    string MemberEmail,
    string DeniedEmail,
    string ForeignOwnerEmail);
