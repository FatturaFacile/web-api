// <copyright file="SaveToleranceSettingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Handles <see cref="SaveToleranceSettingCommand"/> (Laravel "GoodsReceivingSettingsService::saveTolerance"): a buyer saves the
/// tolerance of a scope; the scope must name a record of the company.
/// </summary>
/// <param name="settings">The tolerance settings.</param>
/// <param name="scopes">The scope directory.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveToleranceSettingCommandHandler(
    IRepository<GoodsReceivingToleranceSetting> settings,
    ScopeDirectory scopes,
    GoodsReceivingAccess access,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveToleranceSettingCommand, ToleranceSettingDto>
{
    /// <summary>
    /// Builds the view of a setting.
    /// </summary>
    /// <param name="setting">The setting.</param>
    /// <param name="labels">The display labels by "type:id".</param>
    /// <returns>The view.</returns>
    public static ToleranceSettingDto Present(GoodsReceivingToleranceSetting setting, IReadOnlyDictionary<string, string> labels)
    {
        ArgumentNullException.ThrowIfNull(setting);
        ArgumentNullException.ThrowIfNull(labels);
        string? label = null;
        if (setting.ScopeId is { } scopeId)
        {
            _ = labels.TryGetValue(ScopeDirectory.Key(setting.ScopeType, scopeId), out label);
        }

        return new ToleranceSettingDto(
            setting.Id,
            setting.ScopeType,
            setting.ScopeId,
            label,
            setting.OverDeliveryTolerancePct,
            setting.UnderDeliveryTolerancePct,
            setting.EnforcementMode);
    }

    /// <inheritdoc/>
    public Task<ToleranceSettingDto> Handle(SaveToleranceSettingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ToleranceSettingDto> HandleCoreAsync(SaveToleranceSettingCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureBuyerAsync(cancellationToken).ConfigureAwait(false);
        var scope = command.ScopeType.Value!;
        var scopeId = string.Equals(scope, DeliveryToleranceScopes.Tenant, StringComparison.Ordinal) ? null : command.ScopeId.Value;
        if (scopeId is { } id && !await scopes.ExistsAsync(scope, id, cancellationToken).ConfigureAwait(false))
        {
            throw GoodsReceivingErrors.InvalidScope(scope);
        }

        var existing = (await settings.ListAsync(s => s.ScopeType == scope && s.ScopeId == scopeId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var setting = existing is null ? null : await settings.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        if (setting is null)
        {
            setting = new GoodsReceivingToleranceSetting(scope, scopeId);
            setting.AssignTenant(tenants.TenantId);
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        setting.Set(
            Math.Round(command.OverDeliveryTolerancePct.Value!.Value, 2, MidpointRounding.AwayFromZero),
            Math.Round(command.UnderDeliveryTolerancePct.Value!.Value, 2, MidpointRounding.AwayFromZero),
            command.EnforcementMode.Value!);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var labels = await scopes.LabelsAsync([(setting.ScopeType, setting.ScopeId)], cancellationToken).ConfigureAwait(false);
        return Present(setting, labels);
    }
}
