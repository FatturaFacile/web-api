// <copyright file="DmsVaultTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Infrastructure.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers that reach into the encrypted vault of the document manager.</summary>
public static class DmsVaultTestSupport
{
    /// <summary>Changes the last byte of a vault file, as bit rot or tampering would.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="blobId">The vault file.</param>
    /// <returns>A task.</returns>
    public static Task DamageAsync(ApiFactory factory, Guid blobId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return DamageCoreAsync(factory, blobId);
    }

    private static async Task DamageCoreAsync(ApiFactory factory, Guid blobId)
    {
        var path = await factory.InGlobalScopeAsync(db => db.Set<DmsBlob>().IgnoreQueryFilters().Where(b => b.Id == blobId).Select(b => b.StoragePath).FirstAsync());
        var configured = factory.Services.GetRequiredService<IOptions<DmsVaultOptions>>().Value.Directory;
        var root = string.IsNullOrWhiteSpace(configured) ? Path.Combine(AppContext.BaseDirectory, "App_Data", "dms-vault") : configured;
        var full = Path.GetFullPath(Path.Combine(root, path));
        var bytes = await File.ReadAllBytesAsync(full);
        bytes[^1] ^= 0xFF;
        await File.WriteAllBytesAsync(full, bytes);
    }
}
