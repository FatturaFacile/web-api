// <copyright file="GetAgentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Handles <see cref="GetAgentQuery"/>.
/// </summary>
/// <param name="reader">The reader.</param>
public sealed class GetAgentQueryHandler(AgentReader reader) : IRequestHandler<GetAgentQuery, AgentDto>
{
    /// <inheritdoc/>
    public Task<AgentDto> Handle(GetAgentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.FreshAsync(request.Id, cancellationToken);
    }
}
