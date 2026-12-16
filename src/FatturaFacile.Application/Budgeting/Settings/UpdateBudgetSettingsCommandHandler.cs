// <copyright file="UpdateBudgetSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Settings;

/// <summary>Handles <see cref="UpdateBudgetSettingsCommand"/>.</summary>
/// <param name="access">The access rule.</param>
/// <param name="settings">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateBudgetSettingsCommandHandler(BudgetControlAccess access, IRepository<BudgetSetting> settings, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateBudgetSettingsCommand, BudgetSettingsDto>
{
    /// <inheritdoc/>
    public Task<BudgetSettingsDto> Handle(UpdateBudgetSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetSettingsDto> HandleCoreAsync(UpdateBudgetSettingsCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanManageAsync(cancellationToken).ConfigureAwait(false);
        var current = (await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var target = current ?? new BudgetSetting();
        var amber = request.AmberThresholdPercent.Value ?? target.AmberThresholdPercent;
        var red = request.RedThresholdPercent.Value ?? target.RedThresholdPercent;
        if (amber > red)
        {
            throw BudgetErrors.SettingsThresholds();
        }

        target.AmberThresholdPercent = amber;
        target.RedThresholdPercent = red;
        target.OverrideValidityDays = request.OverrideValidityDays.Value ?? target.OverrideValidityDays;
        if (current is null)
        {
            await settings.AddAsync(target, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(target);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetSettingsDto>(target);
    }
}
