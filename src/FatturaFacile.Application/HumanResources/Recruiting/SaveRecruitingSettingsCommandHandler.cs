// <copyright file="SaveRecruitingSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="SaveRecruitingSettingsCommand"/>.</summary>
/// <param name="settings">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveRecruitingSettingsCommandHandler(IRepository<RecruitingSetting> settings, IUnitOfWork unitOfWork) : IRequestHandler<SaveRecruitingSettingsCommand, RecruitingSettingDto>
{
    /// <inheritdoc/>
    public Task<RecruitingSettingDto> Handle(SaveRecruitingSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecruitingSettingDto> HandleCoreAsync(SaveRecruitingSettingsCommand request, CancellationToken cancellationToken)
    {
        var setting = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = setting is null;
        setting ??= new RecruitingSetting();
        setting.RetentionDays = request.RetentionDays.Value!.Value;
        if (isNew)
        {
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RecruitingSettingDto { Id = setting.Id, RetentionDays = setting.RetentionDays };
    }
}
