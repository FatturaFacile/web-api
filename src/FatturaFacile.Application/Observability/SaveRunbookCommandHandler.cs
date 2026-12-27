// <copyright file="SaveRunbookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="SaveRunbookCommand"/>.</summary>
/// <param name="runbooks">The runbooks.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mediator">Reads the saved runbook back.</param>
public sealed class SaveRunbookCommandHandler(IRepository<Runbook> runbooks, IUnitOfWork unitOfWork, IDateTimeProvider clock, ISender mediator)
    : IRequestHandler<SaveRunbookCommand, RunbookDto>
{
    /// <inheritdoc/>
    public Task<RunbookDto> Handle(SaveRunbookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunbookDto> HandleCoreAsync(SaveRunbookCommand request, CancellationToken cancellationToken)
    {
        Runbook runbook;
        if (request.Id is { } id)
        {
            var found = await runbooks.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false);
            runbook = found.Count > 0 ? found[0] : throw EntityNotFoundException.For("Runbook", id);
            runbooks.Update(runbook);
        }
        else
        {
            runbook = new Runbook { CreatedAt = clock.UtcNow };
            await runbooks.AddAsync(runbook, cancellationToken).ConfigureAwait(false);
        }

        runbook.Title = request.Title!.Trim();
        runbook.Summary = request.Summary;
        runbook.TenantId = request.TenantId;
        runbook.StepsJson = JsonSerializer.Serialize(request.Steps);
        runbook.DiagnosticsJson = request.Diagnostics is null ? runbook.DiagnosticsJson : JsonSerializer.Serialize(request.Diagnostics);
        runbook.EscalationJson = request.Escalation is null ? runbook.EscalationJson : JsonSerializer.Serialize(request.Escalation);
        runbook.OncallJson = request.Oncall is null ? runbook.OncallJson : JsonSerializer.Serialize(request.Oncall);
        runbook.UpdatedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await mediator.Send(new GetRunbookQuery(runbook.Id), cancellationToken).ConfigureAwait(false);
    }
}
