// <copyright file="OaiStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads the settings and configurations of the active company only.</summary>
/// <param name="settings">The settings.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="company">The active company.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="options">The options.</param>
public sealed class OaiStore(
    IRepository<OaiSetting> settings,
    IRepository<OaiCompanyConfiguration> configurations,
    ICompanyBranchProvider company,
    ISecretProtector secrets,
    IOptions<OpenApiInvoiceOptions> options)
{
    private const int SlugLength = 40;
    private const int SecretLength = 48;
    private const string SlugAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";
    private const string SecretAlphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Gets the company the rows belong to.</summary>
    public Guid? CompanyId => company.ActiveCompanyId;

    /// <summary>Generates a webhook secret.</summary>
    /// <returns>The secret in clear.</returns>
    public static string NewWebhookSecret() => RandomNumberGenerator.GetString(SecretAlphabet, SecretLength);

    /// <summary>Gets the settings of the company, adding the default ones (saved with the unit of work) on first use.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked settings.</returns>
    public async Task<OaiSetting> CurrentOrCreateAsync(CancellationToken cancellationToken)
    {
        var active = CompanyId;
        var existing = (await settings.ListAsync(s => s.CompanyId == active, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.CreatedAt).ThenBy(s => s.Id).FirstOrDefault();
        if (existing is not null)
        {
            return await settings.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false) ?? existing;
        }

        var setting = new OaiSetting
        {
            WebhookSlug = RandomNumberGenerator.GetString(SlugAlphabet, SlugLength),
            WebhookSecret = secrets.Protect(NewWebhookSecret()),
            TimeoutSeconds = options.Value.TimeoutSeconds,
        };
        await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        return setting;
    }

    /// <summary>Gets the tracked configurations of the company.</summary>
    /// <param name="country">The country, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configurations.</returns>
    public async Task<IReadOnlyList<OaiCompanyConfiguration>> ConfigurationsAsync(string? country, CancellationToken cancellationToken)
    {
        var active = CompanyId;
        var found = await configurations.ListAsync(c => c.CompanyId == active && (country == null || c.Country == country), cancellationToken).ConfigureAwait(false);
        List<OaiCompanyConfiguration> tracked = [];
        foreach (var id in found.Select(c => c.Id))
        {
            if (await configurations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } row)
            {
                tracked.Add(row);
            }
        }

        return tracked;
    }

    /// <summary>Gets a configuration of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked configuration.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The company has no such configuration.</exception>
    public async Task<OaiCompanyConfiguration> RequireConfigurationAsync(Guid id, CancellationToken cancellationToken)
    {
        var active = CompanyId;
        var row = await configurations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } && row.CompanyId == active ? row : throw OaiErrors.ConfigurationNotFound();
    }
}
