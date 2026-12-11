// <copyright file="DeleteToleranceSettingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Handles <see cref="DeleteToleranceSettingCommand"/> (Laravel "GoodsReceivingSettingsService::deleteTolerance"): the setting is
/// soft-deleted by a buyer, except the company default.
/// </summary>
/// <param name="settings">The tolerance settings.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteToleranceSettingCommandHandler(
    IRepository<GoodsReceivingToleranceSetting> settings,
    GoodsReceivingAccess access,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteToleranceSettingCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteToleranceSettingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteToleranceSettingCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureBuyerAsync(cancellationToken).ConfigureAwait(false);
        var setting = await settings.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw GoodsReceivingErrors.ToleranceSetting();
        if (string.Equals(setting.ScopeType, DeliveryToleranceScopes.Tenant, StringComparison.Ordinal))
        {
            throw GoodsReceivingErrors.DefaultNotRemovable();
        }

        settings.Remove(setting);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
