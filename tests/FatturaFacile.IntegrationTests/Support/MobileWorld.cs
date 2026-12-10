// <copyright file="MobileWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The tenants and users seeded for the mobile HTTP tests.
/// </summary>
/// <param name="TenantId">The tenant under test.</param>
/// <param name="ForeignTenantId">Another tenant.</param>
/// <param name="OwnerId">The owner of the tenant.</param>
/// <param name="OwnerEmail">The owner e-mail.</param>
/// <param name="MemberId">A plain member.</param>
/// <param name="MemberEmail">The member e-mail.</param>
/// <param name="ReaderEmail">A read-only accountant.</param>
/// <param name="DeniedEmail">A member whose access to the mobile module is denied.</param>
/// <param name="PayrollEmail">A member allowed to publish payslips.</param>
/// <param name="StrangerEmail">The owner of the foreign tenant.</param>
/// <param name="StrangerId">The identifier of the owner of the foreign tenant.</param>
public sealed record MobileWorld(Guid TenantId, Guid ForeignTenantId, Guid OwnerId, string OwnerEmail, Guid MemberId, string MemberEmail, string ReaderEmail, string DeniedEmail, string PayrollEmail, string StrangerEmail, Guid StrangerId);
