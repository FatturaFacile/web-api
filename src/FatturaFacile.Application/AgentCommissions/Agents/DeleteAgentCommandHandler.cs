// <copyright file="DeleteAgentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Agents;

/// <summary>
/// Handles <see cref="DeleteAgentCommand"/>. The rules, the sub-agents and the ledger of the agent are left as they are, like
/// the Laravel module does.
/// </summary>
/// <param name="reader">The reader.</param>
/// <param name="profiles">The agent profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteAgentCommandHandler(AgentReader reader, IRepository<AgentProfile> profiles, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAgentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteAgentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var profile = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        profiles.Remove(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
