// <copyright file="ReturnsSettingsProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Common;

/// <summary>
/// Opens the returns settings of the active company (Laravel "ReturnsSettingsService::settings"): a company that has never opened
/// them starts with the default window and the default reason codes.
/// </summary>
/// <param name="settings">The settings.</param>
/// <param name="reasons">The reason codes.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReturnsSettingsProvider(
    IRepository<ReturnsSetting> settings,
    IRepository<ReturnReasonCode> reasons,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Gets the settings of the company, creating them with the default reason codes the first time.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings, tracked by the unit of work.</returns>
    public Task<ReturnsSetting> EnsureAsync(CancellationToken cancellationToken) => EnsureCoreAsync(cancellationToken);

    private async Task<ReturnsSetting> EnsureCoreAsync(CancellationToken cancellationToken)
    {
        var existing = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var setting = existing is null ? null : await settings.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        var isNew = setting is null;
        setting ??= new ReturnsSetting();
        var seed = !setting.ReasonCodesSeeded;
        if (isNew)
        {
            setting.AssignTenant(tenants.TenantId);
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }

        if (seed)
        {
            await SeedReasonsAsync(cancellationToken).ConfigureAwait(false);
            setting.MarkReasonCodesSeeded();
            if (!isNew)
            {
                settings.Update(setting);
            }
        }

        var changed = isNew || seed;
        if (changed)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return setting;
    }

    private async Task SeedReasonsAsync(CancellationToken cancellationToken)
    {
        if (await reasons.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false) > 0)
        {
            return;
        }

        foreach (var (code, label, isDefect) in ReturnReasonDefaults.All)
        {
            var reason = new ReturnReasonCode(code, label);
            reason.Set(label, isDefect, isActive: true);
            reason.AssignTenant(tenants.TenantId);
            await reasons.AddAsync(reason, cancellationToken).ConfigureAwait(false);
        }
    }
}
