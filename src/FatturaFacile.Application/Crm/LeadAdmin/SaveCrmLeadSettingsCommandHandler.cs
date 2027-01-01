// <copyright file="SaveCrmLeadSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="SaveCrmLeadSettingsCommand"/>.</summary>
/// <param name="repository">The settings repository.</param>
/// <param name="settings">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmLeadSettingsCommandHandler(IRepository<CrmLeadSetting> repository, CrmLeadSettingsStore settings, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmLeadSettingsCommand, CrmLeadSettingDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadSettingDto> Handle(SaveCrmLeadSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadSettingDto> HandleCoreAsync(SaveCrmLeadSettingsCommand request, CancellationToken cancellationToken)
    {
        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var isNew = !await repository.AnyAsync(s => s.Id == setting.Id, cancellationToken).ConfigureAwait(false);
        setting.WarmThreshold = request.WarmThreshold ?? setting.WarmThreshold;
        setting.HotThreshold = request.HotThreshold ?? setting.HotThreshold;
        setting.AutoQualifyThreshold = request.AutoQualifyThreshold ?? setting.AutoQualifyThreshold;
        setting.DedupMode = request.DedupMode ?? setting.DedupMode;
        setting.DedupLevenshteinMax = request.DedupLevenshteinMax ?? setting.DedupLevenshteinMax;
        setting.DedupSimilarityMin = request.DedupSimilarityMin ?? setting.DedupSimilarityMin;
        setting.DefaultCountry = request.DefaultCountry?.ToUpperInvariant() ?? setting.DefaultCountry;
        if (setting.WarmThreshold >= setting.HotThreshold)
        {
            throw new FieldRuleViolationException("crm_thresholds_order", "warm_threshold", "The warm threshold must be lower than the hot threshold.");
        }

        if (isNew)
        {
            await repository.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            repository.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmLeadSettingDto.From(setting);
    }
}
