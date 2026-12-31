// <copyright file="GetRunbookQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetRunbookQuery"/>.</summary>
/// <param name="runbooks">The runbooks.</param>
/// <param name="rules">The alert rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetRunbookQueryHandler(IRepository<Runbook> runbooks, IRepository<AlertRule> rules, IMapper mapper)
    : IRequestHandler<GetRunbookQuery, RunbookDto>
{
    /// <inheritdoc/>
    public Task<RunbookDto> Handle(GetRunbookQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunbookDto> HandleCoreAsync(GetRunbookQuery request, CancellationToken cancellationToken)
    {
        var found = await runbooks.ListAsync(r => r.Id == request.Id, cancellationToken).ConfigureAwait(false);
        var runbook = found.Count > 0 ? found[0] : throw EntityNotFoundException.For("Runbook", request.Id);
        var count = await rules.CountAsync(r => r.RunbookId == request.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<RunbookDto>(runbook) with { RuleCount = count };
    }
}
