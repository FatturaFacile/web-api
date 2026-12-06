// <copyright file="IamAccessSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding helpers of the invitation, registration and personal data HTTP tests.
/// </summary>
public static class IamAccessSupport
{
    public const string Invitations = "/api/v1/auth/invitations";

    public const string Register = "/api/v1/auth/register";

    public const string Unmask = "/api/v1/security/pii/unmask";

    public static Task<string> SeedInvitationAsync(this ApiFactory factory, Guid tenantId, string email, DateTime? expiresAt = null, bool revoked = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var token = OpaqueToken.Generate();
            var invitation = new TenantInvitation(email, TenantRoles.Member, OpaqueToken.Hash(token), expiresAt ?? DateTime.UtcNow.AddDays(3));
            invitation.AssignTenant(tenantId);
            if (revoked)
            {
                invitation.Revoke(DateTime.UtcNow);
            }

            ctx.Add(invitation);
            await ctx.SaveChangesAsync();
            return token;
        });
    }

    public static object AcceptBody(string name, string password) => new { name, password, password_confirmation = password };

    public static object RegistrationBody(string email, string password = TestData.Password) => new
    {
        first_name = "Ada",
        last_name = "Lovelace",
        email,
        password,
        password_confirmation = password,
        company_name = "Analytical Engines SA",
        country = "CH",
        tax_id = "CHE-116.281.710",
        terms_accepted = true,
        privacy_accepted = true,
    };
}
