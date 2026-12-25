// <copyright file="GetHealthExpenseSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HealthExpenses;
using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Handles <see cref="GetHealthExpenseSettingsQuery"/>: defaults are returned, not stored, when none exist.</summary>
/// <param name="reader">The settings reader.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetHealthExpenseSettingsQueryHandler(HealthExpenseSettingsReader reader, IMapper mapper)
    : IRequestHandler<GetHealthExpenseSettingsQuery, HealthExpenseSettingDto>
{
    /// <inheritdoc/>
    public Task<HealthExpenseSettingDto> Handle(GetHealthExpenseSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<HealthExpenseSettingDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var settings = await reader.FindAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<HealthExpenseSettingDto>(settings ?? new HealthExpenseSetting());
    }
}
