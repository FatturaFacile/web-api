// <copyright file="SaveCommissionSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Handles <see cref="SaveCommissionSettingsCommand"/> (Laravel "SalesCommissionController::saveSettings"): the tenant has
/// one settings row, created on the first save.
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="settings">The settings repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveCommissionSettingsCommandHandler(
    CommissionAccessGuard guard,
    IRepository<SalesCommissionSetting> settings,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveCommissionSettingsCommand, CommissionSettingsDto>
{
    /// <inheritdoc/>
    public Task<CommissionSettingsDto> Handle(SaveCommissionSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommissionSettingsDto> HandleCoreAsync(SaveCommissionSettingsCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var created = setting is null;
        setting ??= new SalesCommissionSetting();
        setting.SetAccounts(command.ExpenseAccountId.Value!.Value, command.PayableAccountId.Value!.Value);
        if (created)
        {
            setting.AssignTenant(tenants.TenantId);
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CommissionSettingsDto>(setting);
    }
}
