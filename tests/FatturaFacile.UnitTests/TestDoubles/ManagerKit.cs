// <copyright file="ManagerKit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A <see cref="SalesManagerGuard"/> over in-memory memberships, for the handlers only a sales manager may call.
/// </summary>
public sealed class ManagerKit
{
    private readonly InMemoryRepository<TenantMembership> _memberships = new();

    public ManagerKit(string role)
    {
        var user = new Mock<ICurrentUserService>();
        user.SetupGet(u => u.UserId).Returns(UserId);
        Tenants.SetupGet(t => t.TenantId).Returns(TenantId);
        _memberships.Items.Add(new TenantMembership(TenantId, UserId, role));
        Guard = new SalesManagerGuard(_memberships, user.Object, Tenants.Object);
    }

    public Guid TenantId { get; } = Guid.NewGuid();

    public Guid UserId { get; } = Guid.NewGuid();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public SalesManagerGuard Guard { get; }

    public static ManagerKit Manager() => new("sales_manager");

    public static ManagerKit Viewer() => new("viewer");
}
