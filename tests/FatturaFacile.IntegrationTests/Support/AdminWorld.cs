// <copyright file="AdminWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The records seeded for the platform administration HTTP tests.
/// </summary>
/// <param name="Suffix">The unique suffix of the seeded names.</param>
/// <param name="TenantId">The company with an owner and a member.</param>
/// <param name="TenantName">The name of that company.</param>
/// <param name="OtherTenantId">A company without members.</param>
/// <param name="OwnerId">The only owner of the company.</param>
/// <param name="OwnerEmail">The e-mail of the owner (not a platform administrator).</param>
/// <param name="MemberId">A member of the company with a read grant on crm.</param>
/// <param name="MemberEmail">The e-mail of the member.</param>
/// <param name="RequesterId">A user with a verified e-mail and no membership.</param>
/// <param name="RequesterEmail">The e-mail of that user.</param>
/// <param name="UnverifiedId">A user who has not verified the e-mail address.</param>
public sealed record AdminWorld(
    string Suffix,
    Guid TenantId,
    string TenantName,
    Guid OtherTenantId,
    Guid OwnerId,
    string OwnerEmail,
    Guid MemberId,
    string MemberEmail,
    Guid RequesterId,
    string RequesterEmail,
    Guid UnverifiedId);
