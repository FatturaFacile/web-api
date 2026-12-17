// <copyright file="GetBudgetAvailabilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Budgeting;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="GetBudgetAvailabilityQuery"/>.</summary>
/// <param name="availability">The availability.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetBudgetAvailabilityQueryHandler(BudgetAvailabilityCalculator availability, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<GetBudgetAvailabilityQuery, BudgetAvailabilityDto>
{
    /// <inheritdoc/>
    public Task<BudgetAvailabilityDto> Handle(GetBudgetAvailabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Guid? Id(string? value) => string.IsNullOrEmpty(value) ? null : Guid.Parse(value, CultureInfo.InvariantCulture);

    private async Task<BudgetAvailabilityDto> HandleCoreAsync(GetBudgetAvailabilityQuery request, CancellationToken cancellationToken)
    {
        var scope = new SpendRequest
        {
            SourceType = BudgetSourceTypes.Requisition,
            Stage = BudgetSpendStages.Submit,
            Amount = 0m,
            AccountId = Id(request.AccountId),
            CostCenterId = Id(request.CostCenterId),
            ProjectId = Id(request.ProjectId),
            Date = string.IsNullOrEmpty(request.Date)
                ? DateOnly.FromDateTime(clock.UtcNow)
                : DateOnly.ParseExact(request.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        var figures = await availability.ForAsync(scope, cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetAvailabilityDto>(figures);
    }
}
