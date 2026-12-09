// <copyright file="ListAgentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Handles <see cref="ListAgentsQuery"/>.
/// </summary>
/// <param name="reader">The reader.</param>
public sealed class ListAgentsQueryHandler(AgentReader reader) : IRequestHandler<ListAgentsQuery, IReadOnlyList<AgentDto>>
{
    private static readonly string[] TrueTexts = ["1", "true", "on", "yes"];

    /// <inheritdoc/>
    public Task<IReadOnlyList<AgentDto>> Handle(ListAgentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var type = string.IsNullOrWhiteSpace(request.AgentType) ? null : request.AgentType;
        bool? active = string.IsNullOrWhiteSpace(request.IsActive)
            ? null
            : TrueTexts.Contains(request.IsActive.Trim(), StringComparer.OrdinalIgnoreCase);
        return reader.ListAsync(type, active, cancellationToken);
    }
}
