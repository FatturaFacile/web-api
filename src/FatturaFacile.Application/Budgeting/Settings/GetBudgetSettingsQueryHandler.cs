// <copyright file="GetBudgetSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Settings;

/// <summary>Handles <see cref="GetBudgetSettingsQuery"/>; a company without settings has the defaults.</summary>
/// <param name="settings">The settings.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetBudgetSettingsQueryHandler(IRepository<BudgetSetting> settings, IMapper mapper)
    : IRequestHandler<GetBudgetSettingsQuery, BudgetSettingsDto>
{
    /// <inheritdoc/>
    public async Task<BudgetSettingsDto> Handle(GetBudgetSettingsQuery request, CancellationToken cancellationToken)
    {
        var current = (await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new BudgetSetting();
        return mapper.Map<BudgetSettingsDto>(current);
    }
}
