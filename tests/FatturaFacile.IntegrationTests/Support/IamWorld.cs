// <copyright file="IamWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The tenants and users seeded for the authentication and security HTTP tests.
/// </summary>
/// <param name="TenantId">The tenant under test.</param>
/// <param name="ForeignTenantId">Another tenant.</param>
/// <param name="OwnerId">The owner of the tenant.</param>
/// <param name="OwnerEmail">The owner e-mail.</param>
/// <param name="MemberId">A plain member without access to the security settings.</param>
/// <param name="MemberEmail">The member e-mail.</param>
/// <param name="ReaderEmail">A read-only accountant.</param>
/// <param name="StrangerId">The owner of the foreign tenant.</param>
/// <param name="StrangerEmail">The foreign owner e-mail.</param>
public sealed record IamWorld(Guid TenantId, Guid ForeignTenantId, Guid OwnerId, string OwnerEmail, Guid MemberId, string MemberEmail, string ReaderEmail, Guid StrangerId, string StrangerEmail);
