// <copyright file="TestDerivationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>Handles <see cref="TestDerivationQuery"/>.</summary>
/// <param name="rules">The derivation rules.</param>
/// <param name="centers">The centers.</param>
/// <param name="clock">The clock.</param>
public sealed class TestDerivationQueryHandler(IRepository<AnalyticalDerivationRule> rules, IRepository<AnalyticalCenter> centers, TimeProvider clock)
    : IRequestHandler<TestDerivationQuery, DerivationResultDto>
{
    /// <inheritdoc/>
    public Task<DerivationResultDto> Handle(TestDerivationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DerivationResultDto> HandleCoreAsync(TestDerivationQuery request, CancellationToken cancellationToken)
    {
        var active = await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        var defaults = await DerivationCenters.DefaultsAsync(centers, cancellationToken).ConfigureAwait(false);
        var date = request.Date ?? DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var context = new DerivationContext(date, request.AccountingCauseId, request.JournalType, request.ProductId, request.ProductCategoryId, request.AccountId, request.CounterpartyType, request.CounterpartyId);
        var resolution = DerivationEngine.Resolve(active, context, request.Chosen, defaults);
        return new DerivationResultDto
        {
            Dimensions = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                [DerivationEngine.NameOf(0)] = resolution.Dimensions.CostCenterId?.ToString(),
                [DerivationEngine.NameOf(1)] = resolution.Dimensions.ProfitCenterId?.ToString(),
                [DerivationEngine.NameOf(2)] = resolution.Dimensions.ProjectId?.ToString(),
                [DerivationEngine.NameOf(3)] = resolution.Dimensions.ProductLineId?.ToString(),
                [DerivationEngine.NameOf(4)] = resolution.Dimensions.CostElementType,
            },
            Provenance = resolution.Provenance,
            Source = resolution.Source,
            RuleIds = resolution.RuleIds,
        };
    }
}
