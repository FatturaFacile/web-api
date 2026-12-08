// <copyright file="EbillSettingStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Common;

/// <summary>
/// Reads and creates the eBill issuers of the current tenant. The default issuer comes first, then the oldest one.
/// </summary>
/// <param name="settings">The issuers.</param>
public sealed class EbillSettingStore(IRepository<EbillSetting> settings)
{
    private const int SlugLength = 40;
    private const string SlugAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>
    /// Lists the issuers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issuers, not tracked.</returns>
    public async Task<IReadOnlyList<EbillSetting>> ListAsync(CancellationToken cancellationToken)
    {
        var all = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. all.OrderByDescending(s => s.IsDefault).ThenBy(s => s.CreatedAt).ThenBy(s => s.Id)];
    }

    /// <summary>
    /// Finds the default issuer.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked issuer, or <see langword="null"/> when the company has none.</returns>
    public async Task<EbillSetting?> FindDefaultAsync(CancellationToken cancellationToken)
    {
        var all = await ListAsync(cancellationToken).ConfigureAwait(false);
        return all.Count == 0 ? null : await settings.GetByIdAsync(all[0].Id, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the default issuer, creating it on first use.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked issuer.</returns>
    public async Task<EbillSetting> CurrentOrCreateAsync(CancellationToken cancellationToken) =>
        await FindDefaultAsync(cancellationToken).ConfigureAwait(false) ?? await CreateAsync(cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Gets an issuer by its identifier.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked issuer.</returns>
    /// <exception cref="EntityNotFoundException">The issuer does not exist.</exception>
    public async Task<EbillSetting> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var setting = await settings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return setting is { IsDeleted: false }
            ? setting
            : throw new EntityNotFoundException(EbillErrors.IssuerNotFound, "The eBill issuer does not exist.", parameters: null);
    }

    /// <summary>
    /// Adds an issuer; the first one of a company is its default one.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked issuer, saved with the unit of work.</returns>
    public async Task<EbillSetting> CreateAsync(CancellationToken cancellationToken)
    {
        var first = await settings.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false) == 0;
        var setting = new EbillSetting(RandomNumberGenerator.GetString(SlugAlphabet, SlugLength));
        setting.SetDefault(first);
        await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        return setting;
    }

    /// <summary>
    /// Makes an issuer the only default one.
    /// </summary>
    /// <param name="setting">The tracked issuer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the flags are changed.</returns>
    public Task MakeDefaultAsync(EbillSetting setting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return MakeDefaultCoreAsync(setting, cancellationToken);
    }

    /// <summary>
    /// Deletes an issuer.
    /// </summary>
    /// <param name="setting">The tracked issuer.</param>
    public void Remove(EbillSetting setting) => settings.Remove(setting);

    /// <summary>
    /// Gets the issuer a transmission was sent with, or the default one when it no longer exists.
    /// </summary>
    /// <param name="issuerId">The issuer of the transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issuer, or <see langword="null"/> when the company has none.</returns>
    public async Task<EbillSetting?> FindForTransmissionAsync(Guid? issuerId, CancellationToken cancellationToken)
    {
        var issuer = issuerId is { } id ? await settings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return issuer is { IsDeleted: false } ? issuer : await FindDefaultAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task MakeDefaultCoreAsync(EbillSetting setting, CancellationToken cancellationToken)
    {
        var others = await settings.ListAsync(s => s.IsDefault && s.Id != setting.Id, cancellationToken).ConfigureAwait(false);
        foreach (var id in others.Select(s => s.Id))
        {
            var other = await settings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            other?.SetDefault(isDefault: false);
        }

        setting.SetDefault(isDefault: true);
    }
}
