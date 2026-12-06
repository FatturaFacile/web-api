// <copyright file="DevelopmentDataSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds a demo tenant with a headquarters company and branch and an owner account, when
/// <see cref="PersistenceOptions.SeedDevelopmentData"/> is on and a development administrator is configured. It does
/// nothing once the administrator exists.
/// </summary>
/// <param name="context">The context.</param>
/// <param name="passwordHasher">The password hasher.</param>
/// <param name="options">The persistence settings.</param>
public sealed class DevelopmentDataSeeder(
    ApplicationDbContext context,
    IPasswordHasher<ApplicationUser> passwordHasher,
    IOptions<PersistenceOptions> options) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 100;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var admin = settings.DevelopmentAdmin;
        if (!settings.SeedDevelopmentData || string.IsNullOrWhiteSpace(admin.Email) || string.IsNullOrWhiteSpace(admin.Password))
        {
            return;
        }

        var normalizedEmail = admin.Email.Trim().ToUpperInvariant();
        if (await context.Users.IgnoreQueryFilters().AnyAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var tenant = new Tenant("Fattura Facile Demo", "Fattura Facile Demo SA", "CH", "CHF");
        tenant.ChangeIban("CH9300762011623852957");
        tenant.ChangeQrIban("CH4431999123000889012");
        var company = new Company("HQ", "Fattura Facile Demo SA", "CH", "CHF");
        company.AssignTenant(tenant.Id);
        var branch = new Branch("HQ", "Sede principale", BranchType.Headquarters);
        branch.AssignTenant(tenant.Id);
        branch.AssignCompany(company.Id);

        var user = new ApplicationUser
        {
            UserName = admin.Email.Trim(),
            NormalizedUserName = normalizedEmail,
            Email = admin.Email.Trim(),
            NormalizedEmail = normalizedEmail,
            EmailConfirmed = true,
            Name = admin.Name,
            Locale = "it",
            IsPlatformAdmin = true,
            ActiveTenantId = tenant.Id,
        };
        user.PasswordHash = passwordHasher.HashPassword(user, admin.Password);

        _ = context.Tenants.Add(tenant);
        _ = context.Companies.Add(company);
        _ = context.Branches.Add(branch);
        _ = context.Users.Add(user);
        _ = context.TenantMemberships.Add(new TenantMembership(tenant.Id, user.Id, TenantRoles.Owner));
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
