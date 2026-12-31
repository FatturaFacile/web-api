// <copyright file="DocumentTrustTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and reads the preservation archive of the document trust HTTP tests: rows are written straight to the database.</summary>
public static class DocumentTrustTestSupport
{
    /// <summary>The route of the module.</summary>
    public const string Root = "/api/v1/document-trust";

    /// <summary>Gets today, as the API sees it.</summary>
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>Adds a package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="name">The name.</param>
    /// <param name="retentionUntil">The day the retention ends.</param>
    /// <param name="status">The state.</param>
    /// <param name="documentClass">The class of document.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedPackageAsync(
        this ApiFactory factory,
        Guid tenantId,
        string name,
        DateOnly? retentionUntil,
        string status = PreservationPackageStatuses.Closed,
        string documentClass = PreservationDocumentClasses.SalesInvoice)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var package = new PreservationPackage
            {
                Name = name,
                DocumentClass = documentClass,
                Status = status,
                RetentionUntil = retentionUntil,
                PackageHash = string.Equals(status, PreservationPackageStatuses.Open, StringComparison.Ordinal) ? null : "hash-" + name,
                ClosedAt = string.Equals(status, PreservationPackageStatuses.Open, StringComparison.Ordinal) ? null : DateTime.UtcNow.AddDays(-30),
            };
            package.AssignTenant(tenantId);
            _ = db.Set<PreservationPackage>().Add(package);
            _ = await db.SaveChangesAsync();
            return package.Id;
        });
    }

    /// <summary>Adds a document to a package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="packageId">The package.</param>
    /// <param name="sequence">The position.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="configure">More fields.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedItemAsync(this ApiFactory factory, Guid tenantId, Guid packageId, int sequence, string fileName, Action<PreservationItem>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var item = new PreservationItem
            {
                PackageId = packageId,
                Sequence = sequence,
                DocumentClass = PreservationDocumentClasses.SalesInvoice,
                SourceType = "invoice",
                SourceId = Guid.NewGuid(),
                FileName = fileName,
                MimeType = "application/xml",
                SizeBytes = 100 + sequence,
                Sha256 = new string((char)('a' + (sequence % 6)), 64),
                StoragePath = "missing/" + Guid.NewGuid().ToString("N"),
            };
            item.AssignTenant(tenantId);
            configure?.Invoke(item);
            _ = db.Set<PreservationItem>().Add(item);
            _ = await db.SaveChangesAsync();
            return item.Id;
        });
    }

    /// <summary>Places a legal hold on a package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="packageId">The package.</param>
    /// <param name="released">Whether the hold was released already.</param>
    /// <returns>A task.</returns>
    public static Task SeedHoldAsync(this ApiFactory factory, Guid tenantId, Guid packageId, bool released = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var hold = new PreservationPackageHold
            {
                PackageId = packageId,
                Reason = "Litigation",
                PlacedAt = DateTime.UtcNow,
                ReleasedAt = released ? DateTime.UtcNow : null,
            };
            hold.AssignTenant(tenantId);
            _ = db.Set<PreservationPackageHold>().Add(hold);
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Changes a stored package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The package.</param>
    /// <param name="change">The change.</param>
    /// <returns>A task.</returns>
    public static Task ChangePackageAsync(this ApiFactory factory, Guid id, Action<PreservationPackage> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(change);
        return factory.InGlobalScopeAsync(async db =>
        {
            change(await db.Set<PreservationPackage>().IgnoreQueryFilters().SingleAsync(p => p.Id == id));
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Releases every legal hold of a package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="packageId">The package.</param>
    /// <returns>A task.</returns>
    public static Task ReleaseHoldsAsync(this ApiFactory factory, Guid packageId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            foreach (var hold in await db.Set<PreservationPackageHold>().IgnoreQueryFilters().Where(h => h.PackageId == packageId).ToListAsync())
            {
                hold.ReleasedAt = DateTime.UtcNow;
            }

            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Adds a disposal proposal.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="packageId">The package.</param>
    /// <param name="status">The state.</param>
    /// <param name="proposedBy">Who proposed it.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedProposalAsync(this ApiFactory factory, Guid tenantId, Guid packageId, string status, Guid proposedBy)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var proposal = new PreservationDisposalProposal
            {
                PackageId = packageId,
                Status = status,
                ExpiryDate = Today.AddDays(-1),
                ProposedBy = proposedBy,
                ProposedAt = DateTime.UtcNow,
                DecidedBy = string.Equals(status, PreservationProposalStatuses.Pending, StringComparison.Ordinal) ? null : proposedBy,
            };
            proposal.AssignTenant(tenantId);
            _ = db.Set<PreservationDisposalProposal>().Add(proposal);
            _ = await db.SaveChangesAsync();
            return proposal.Id;
        });
    }

    /// <summary>Stores a file in the vault of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="content">The content.</param>
    /// <returns>Where the file lives.</returns>
    public static Task<string> StoreVaultFileAsync(this ApiFactory factory, Guid tenantId, string content)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return StoreVaultFileCoreAsync(factory, tenantId, content);
    }

    /// <summary>Tells whether a file is still in the vault of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="path">Where the file lives.</param>
    /// <returns>True when the file exists.</returns>
    public static Task<bool> VaultFileExistsAsync(this ApiFactory factory, Guid tenantId, string path)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return VaultFileExistsCoreAsync(factory, tenantId, path);
    }

    /// <summary>Reads a stored package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The package.</param>
    /// <returns>The stored package.</returns>
    public static Task<PreservationPackage> StoredPackageAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<PreservationPackage>().IgnoreQueryFilters().SingleAsync(p => p.Id == id));
    }

    /// <summary>Reads the stored items of a package, the removed ones too.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="packageId">The package.</param>
    /// <returns>The items.</returns>
    public static Task<IReadOnlyList<PreservationItem>> StoredItemsAsync(this ApiFactory factory, Guid packageId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PreservationItem>>(async db =>
            await db.Set<PreservationItem>().IgnoreQueryFilters().Where(i => i.PackageId == packageId).OrderBy(i => i.Sequence).ToListAsync());
    }

    /// <summary>Reads the stored access log of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The log lines.</returns>
    public static Task<IReadOnlyList<PreservationAccessLog>> StoredAccessLogsAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PreservationAccessLog>>(async db =>
            await db.Set<PreservationAccessLog>().IgnoreQueryFilters().Where(l => EF.Property<Guid?>(l, "TenantId") == tenantId).ToListAsync());
    }

    /// <summary>Adds an administrator to a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="label">A word that makes the address unique.</param>
    /// <returns>The user and the e-mail address.</returns>
    public static Task<(Guid UserId, string Email)> AddAdministratorAsync(this ApiFactory factory, Guid tenantId, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var user = await TestData.AddUserAsync(db, $"{label}-admin-{Guid.NewGuid().ToString("N")[..8]}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(db, tenantId, user.Id, TenantRoles.Admin);
            return (user.Id, user.Email!);
        });
    }

    /// <summary>Changes a stored item.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The item.</param>
    /// <param name="change">The change.</param>
    /// <returns>A task.</returns>
    public static Task ChangeItemAsync(this ApiFactory factory, Guid id, Action<PreservationItem> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(change);
        return factory.InGlobalScopeAsync(async db =>
        {
            change(await db.Set<PreservationItem>().IgnoreQueryFilters().SingleAsync(i => i.Id == id));
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Reads the stored integrity checks of a package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="packageId">The package.</param>
    /// <returns>The checks, oldest first.</returns>
    public static Task<IReadOnlyList<PreservationVerification>> StoredVerificationsAsync(this ApiFactory factory, Guid packageId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PreservationVerification>>(async db =>
            await db.Set<PreservationVerification>().IgnoreQueryFilters().Where(v => v.PackageId == packageId).OrderBy(v => v.VerifiedAt).ToListAsync());
    }

    /// <summary>Reads the stored legal holds of a package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="packageId">The package.</param>
    /// <returns>The holds.</returns>
    public static Task<IReadOnlyList<PreservationPackageHold>> StoredHoldsAsync(this ApiFactory factory, Guid packageId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PreservationPackageHold>>(async db =>
            await db.Set<PreservationPackageHold>().IgnoreQueryFilters().Where(h => h.PackageId == packageId).ToListAsync());
    }

    /// <summary>Adds an integrity check to a package.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="packageId">The package.</param>
    /// <param name="result">The result.</param>
    /// <param name="minutesAgo">How long ago the check ran.</param>
    /// <returns>A task.</returns>
    public static Task SeedVerificationAsync(this ApiFactory factory, Guid tenantId, Guid packageId, string result, int minutesAgo = 0)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var verification = new PreservationVerification
            {
                PackageId = packageId,
                Result = result,
                ManifestOk = true,
                VerifiedAt = DateTime.UtcNow.AddMinutes(-minutesAgo),
            };
            verification.AssignTenant(tenantId);
            _ = db.Set<PreservationVerification>().Add(verification);
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    private static async Task<string> StoreVaultFileCoreAsync(ApiFactory factory, Guid tenantId, string content)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var vault = scope.ServiceProvider.GetRequiredService<IDmsVault>();
        return (await vault.StoreAsync(tenantId, Encoding.UTF8.GetBytes(content), CancellationToken.None)).StoragePath;
    }

    private static async Task<bool> VaultFileExistsCoreAsync(ApiFactory factory, Guid tenantId, string path)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var vault = scope.ServiceProvider.GetRequiredService<IDmsVault>();
        return await vault.ReadAsync(tenantId, path, CancellationToken.None) is not null;
    }
}
