// <copyright file="GetConditionRuleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Handles <see cref="GetConditionRuleQuery"/>.</summary>
/// <param name="book">The rule book.</param>
public sealed class GetConditionRuleQueryHandler(ConditionRuleBook book) : IRequestHandler<GetConditionRuleQuery, ConditionRuleDto>
{
    /// <inheritdoc/>
    public Task<ConditionRuleDto> Handle(GetConditionRuleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConditionRuleDto> HandleCoreAsync(GetConditionRuleQuery request, CancellationToken cancellationToken) =>
        await book.DescribeAsync(await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
}
