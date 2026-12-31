// <copyright file="AdminHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// In-memory collaborators of the platform administration handlers.
/// </summary>
public sealed class AdminHarness
{
    public static readonly DateTime Now = new(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);

    public AdminHarness()
    {
        Tenants = new InMemoryRepository<Tenant>();
        Memberships = new InMemoryRepository<TenantMembership>();
        Modules = new InMemoryRepository<ModulePermission>(
            new ModulePermission("crm", ModuleAccessLevel.Read, [TenantRoles.Owner]),
            new ModulePermission("sales", ModuleAccessLevel.Read, [TenantRoles.Owner]));
        Requests = new InMemoryRepository<TenantAccessRequest>();
        Clock.SetupGet(c => c.UtcNow).Returns(Now);
        CurrentUser.SetupGet(u => u.UserId).Returns(AdminId);
        _ = UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = Directory.Setup(d => d.FindUserAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => Accounts.FirstOrDefault(a => a.Id == id));
        _ = Directory.Setup(d => d.ListUsersAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<Guid> ids, CancellationToken _) => [.. Accounts.Where(a => ids.Contains(a.Id))]);
        _ = Directory.Setup(d => d.VerifiedUserIds())
            .Returns(() => Accounts.Where(a => a.EmailVerifiedAt is not null).Select(a => a.Id).AsQueryable());
        _ = Directory.Setup(d => d.CountPendingInvitationsAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => PendingInvitations);
    }

    public Guid AdminId { get; } = Guid.NewGuid();

    public int PendingInvitations { get; set; }

    public IList<AdminAccount> Accounts { get; } = [];

    public InMemoryRepository<Tenant> Tenants { get; }

    public InMemoryRepository<TenantMembership> Memberships { get; }

    public InMemoryRepository<ModulePermission> Modules { get; }

    public InMemoryRepository<TenantAccessRequest> Requests { get; }

    public Mock<IPlatformAdminDirectory> Directory { get; } = new();

    public Mock<ISecurityAuditWriter> Audit { get; } = new();

    public Mock<IAuthMailer> Mailer { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public AdminAccount AddAccount(bool verified = true, string? name = null)
    {
        var id = Guid.NewGuid();
        var account = new AdminAccount(id, name ?? ("User " + id.ToString("N")[..4]), id.ToString("N")[..6] + "@x.test", true, verified ? Now : null, "it");
        Accounts.Add(account);
        return account;
    }

    public Tenant AddTenant(string name = "Acme", string country = "IT", string? vat = null, string? uid = null)
    {
        var tenant = new Tenant(name, name, country);
        tenant.SetFiscalIdentifiers(fiscalCode: null, vatNumber: vat, uidNumber: uid);
        Tenants.Items.Add(tenant);
        return tenant;
    }

    public TenantMembership AddMembership(Guid tenantId, Guid userId, string role = TenantRoles.Member, bool suspended = false, params string[] permissions)
    {
        var membership = new TenantMembership(tenantId, userId, role);
        membership.ReplacePermissions(permissions);
        if (suspended)
        {
            membership.Suspend(Now);
        }

        Memberships.Items.Add(membership);
        return membership;
    }

    public TenantAccessRequest AddRequest(Guid userId, string company = "Acme Srl", string taxId = "01234567890", string country = "IT")
    {
        var request = new TenantAccessRequest(userId, company, taxId, country);
        Requests.Items.Add(request);
        return request;
    }

    public UserTenantAccessReader Reader() => new(Memberships, Tenants, Modules);

    public TenantPlanDescriber Describer() => new(Memberships, Directory.Object, Clock.Object);

    public TenantAccessRequestAssembler Assembler() => new(Tenants, Directory.Object);

    public TenantAccessRequestDecider Decider() => new(Requests, Memberships, Directory.Object, CurrentUser.Object, Clock.Object, GovernanceSodFixtures.Create());

    public TenantAccessRequestOutcome Outcome() => new(Requests, Audit.Object, Mailer.Object, Assembler(), Clock.Object, UnitOfWork.Object);
}
