// <copyright file="BackupHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.TenantBackups;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.TenantBackups;

/// <summary>
/// The collaborators of the backup services, wired with in-memory fakes.
/// </summary>
public sealed class BackupHarness
{
    public static readonly Guid TenantId = Guid.NewGuid();

    public static readonly Guid UserId = Guid.NewGuid();

    public BackupHarness()
    {
        _ = Clock.SetupGet(c => c.UtcNow).Returns(() => Now);
        _ = UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _ = Archive.Setup(a => a.CreateAsync(TenantId, It.IsAny<CancellationToken>())).ReturnsAsync(() => ArchiveBytes.ToArray());
        _ = TenantProvider.SetupGet(t => t.TenantId).Returns(TenantId);
        _ = User.SetupGet(u => u.UserId).Returns(UserId);
        Service = new TenantBackupService(Backups, UnitOfWork.Object, Archive.Object, Protector, Files, Clock.Object, Options.Create(Settings));
        Tenant = new Tenant("Acme", "Acme AG", "CH", "CHF");
        _ = Tenants.Setup(t => t.GetByIdAsync(TenantId, It.IsAny<CancellationToken>())).ReturnsAsync(Tenant);
        Restore = new TenantRestoreService(Archive.Object, Service, Tenants.Object, UnitOfWork.Object);
    }

    public DateTime Now { get; set; } = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    public ReadOnlyMemory<byte> ArchiveBytes { get; set; } = new byte[] { 1, 2, 3, 4 };

    public BackupOptions Settings { get; } = new();

    public InMemoryBackupRepository Backups { get; } = new();

    public InMemoryBackupFileStore Files { get; } = new();

    public FakeBackupProtector Protector { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<ITenantDataArchive> Archive { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<ITenantProvider> TenantProvider { get; } = new();

    public Mock<ICurrentUserService> User { get; } = new();

    public Mock<IRepository<Tenant>> Tenants { get; } = new();

    public Tenant Tenant { get; }

    public TenantBackupService Service { get; }

    public TenantRestoreService Restore { get; }
}
