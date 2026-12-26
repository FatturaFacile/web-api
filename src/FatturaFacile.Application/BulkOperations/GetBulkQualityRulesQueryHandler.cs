// <copyright file="GetBulkQualityRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="GetBulkQualityRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
public sealed class GetBulkQualityRulesQueryHandler(BulkQualityRules rules) : IRequestHandler<GetBulkQualityRulesQuery, BulkQualityRulesDto>
{
    /// <inheritdoc/>
    public Task<BulkQualityRulesDto> Handle(GetBulkQualityRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkQualityRulesDto> HandleCoreAsync(GetBulkQualityRulesQuery request, CancellationToken cancellationToken)
    {
        var entity = BulkEntityRegistry.Find(request.Entity)!;
        return BulkQualityRulesDto.From(entity.Key, await rules.ForAsync(entity, cancellationToken).ConfigureAwait(false));
    }
}
