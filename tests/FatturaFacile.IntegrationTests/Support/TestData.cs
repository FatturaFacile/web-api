// <copyright file="TestData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Builders of persisted test rows; call them inside a global tenant scope.
/// </summary>
public static class TestData
{
    /// <summary>
    /// The password of the users created by <see cref="AddUserAsync"/> (test value only).
    /// </summary>
    public const string Password = "Test-Password-2026!";

    public static async Task<Tenant> AddTenantAsync(ApplicationDbContext context, string name = "Tenant")
    {
        var tenant = new Tenant(name, name + " SA", "CH", "CHF");
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();
        return tenant;
    }

    public static async Task<Company> AddCompanyAsync(ApplicationDbContext context, Guid tenantId, string code)
    {
        var company = new Company(code, code + " SA", "CH", "CHF");
        company.AssignTenant(tenantId);
        context.Companies.Add(company);
        await context.SaveChangesAsync();
        return company;
    }

    public static async Task<Branch> AddBranchAsync(ApplicationDbContext context, Guid tenantId, Guid? companyId, string code)
    {
        var branch = new Branch(code, "Branch " + code, BranchType.RegisteredBranch);
        branch.AssignTenant(tenantId);
        branch.AssignCompany(companyId);
        context.Branches.Add(branch);
        await context.SaveChangesAsync();
        return branch;
    }

    public static async Task<ApplicationUser> AddUserAsync(ApplicationDbContext context, string email, bool isActive = true, bool isPlatformAdmin = false, Guid? activeTenantId = null)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            EmailConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString("N"),
            Name = "User " + email,
            // The tests read the messages of the API in English
            Locale = "en",
            IsActive = isActive,
            IsPlatformAdmin = isPlatformAdmin,
            ActiveTenantId = activeTenantId,
        };
        user.PasswordHash = new PasswordHasher<ApplicationUser>().HashPassword(user, Password);
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    public static async Task<TenantMembership> AddMembershipAsync(ApplicationDbContext context, Guid tenantId, Guid userId, string role, params string[] permissions)
    {
        var membership = new TenantMembership(tenantId, userId, role);
        membership.ReplacePermissions(permissions);
        context.TenantMemberships.Add(membership);
        await context.SaveChangesAsync();
        return membership;
    }
}
