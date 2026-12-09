// <copyright file="ListRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Handles <see cref="ListRulesQuery"/>; an identifier that is not a UUID matches no rule.
/// </summary>
/// <param name="reader">The reader.</param>
public sealed class ListRulesQueryHandler(RuleReader reader) : IRequestHandler<ListRulesQuery, IReadOnlyList<RuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RuleDto>> Handle(ListRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var text = request.AgentProfileId;
        return string.IsNullOrWhiteSpace(text) ? reader.ListAsync(agentProfileId: null, cancellationToken) : ListFilteredAsync(text, cancellationToken);
    }

    private async Task<IReadOnlyList<RuleDto>> ListFilteredAsync(string text, CancellationToken cancellationToken) =>
        Guid.TryParse(text, out var id) ? await reader.ListAsync(id, cancellationToken).ConfigureAwait(false) : [];
}
