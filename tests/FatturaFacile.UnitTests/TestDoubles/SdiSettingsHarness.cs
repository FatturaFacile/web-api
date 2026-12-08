// <copyright file="SdiSettingsHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Sdi.Channels;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The collaborators of the SDI settings handlers: one tenant, one user with a role and a reversible secret protector.
/// </summary>
public sealed class SdiSettingsHarness
{
    public const string Prefix = "enc:";

    public SdiSettingsHarness(string role = TenantRoles.Owner)
    {
        var userId = Guid.CreateVersion7();
        Tenant = new Tenant("Acme", "Acme SA");
        Tenants = new InMemoryRepository<Tenant>(Tenant);
        Memberships = new InMemoryRepository<TenantMembership>(new TenantMembership(Tenant.Id, userId, role));
        _ = TenantProvider.Setup(p => p.TenantId).Returns(Tenant.Id);
        _ = CurrentUser.Setup(u => u.UserId).Returns(userId);
        _ = Secrets.Setup(s => s.Protect(It.IsAny<string>())).Returns((string value) => Prefix + value);
        _ = Secrets.Setup(s => s.Unprotect(It.IsAny<string>())).Returns((string value) => value.StartsWith(Prefix, StringComparison.Ordinal)
            ? value[Prefix.Length..]
            : throw new System.Security.Cryptography.CryptographicException("Unreadable."));
        _ = Gateway.Setup(g => g.ChannelFor(It.IsAny<Tenant>())).Returns((Tenant tenant) => tenant.SdiChannel);
        _ = Clock.Setup(c => c.UtcNow).Returns(Now);
    }

    public static DateTime Now { get; } = new(2026, 3, 5, 12, 0, 0, DateTimeKind.Utc);

    public Tenant Tenant { get; }

    public InMemoryRepository<Tenant> Tenants { get; }

    public InMemoryRepository<TenantMembership> Memberships { get; }

    public InMemoryRepository<SdiConfiguration> Configurations { get; } = new();

    public InMemoryRepository<SdiInboundLog> Logs { get; } = new();

    public Mock<ITenantProvider> TenantProvider { get; } = new();

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    public Mock<ISecretProtector> Secrets { get; } = new();

    public Mock<ISdiGateway> Gateway { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public SdiChannelPoller Poller => new(Gateway.Object, Clock.Object);

    public static IMapper Mapper() => new MapperConfiguration(cfg => cfg.AddProfile<SdiMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
}
