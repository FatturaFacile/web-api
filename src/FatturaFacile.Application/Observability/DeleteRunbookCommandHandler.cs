// <copyright file="DeleteRunbookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="DeleteRunbookCommand"/>.</summary>
/// <param name="runbooks">The runbooks.</param>
/// <param name="rules">The alert rules.</param>
/// <param name="incidents">The incidents.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRunbookCommandHandler(
    IRepository<Runbook> runbooks,
    IRepository<AlertRule> rules,
    IRepository<AlertIncident> incidents,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRunbookCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteRunbookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteRunbookCommand request, CancellationToken cancellationToken)
    {
        var found = await runbooks.ListAsync(r => r.Id == request.Id, cancellationToken).ConfigureAwait(false);
        var runbook = found.Count > 0 ? found[0] : throw EntityNotFoundException.For("Runbook", request.Id);
        foreach (var rule in await rules.ListAsync(r => r.RunbookId == request.Id, cancellationToken).ConfigureAwait(false))
        {
            rule.RunbookId = null;
            rules.Update(rule);
        }

        foreach (var incident in await incidents.ListAsync(i => i.RunbookId == request.Id, cancellationToken).ConfigureAwait(false))
        {
            incident.RunbookId = null;
            incidents.Update(incident);
        }

        runbooks.Remove(runbook);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
