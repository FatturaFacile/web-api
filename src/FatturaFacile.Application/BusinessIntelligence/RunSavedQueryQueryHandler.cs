// <copyright file="RunSavedQueryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Runs a saved query with the rights of the caller, not of its owner.</summary>
/// <param name="queries">The saved queries.</param>
/// <param name="access">The access rules.</param>
/// <param name="runner">The query runner.</param>
public sealed class RunSavedQueryQueryHandler(IRepository<BiSavedQuery> queries, BiAccess access, BiQueryRunner runner)
    : IRequestHandler<RunSavedQueryQuery, BiQueryOutcomeDto>
{
    /// <inheritdoc />
    public Task<BiQueryOutcomeDto> Handle(RunSavedQueryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BiQueryOutcomeDto> HandleCoreAsync(RunSavedQueryQuery request, CancellationToken cancellationToken)
    {
        var query = await queries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SavedQueryNotFound();
        _ = await access.RequireViewAsync(query, BiVocabulary.SavedQueryResource, cancellationToken).ConfigureAwait(false);
        return await runner.RunAsync(SavedQueryContent.Read(query), cancellationToken).ConfigureAwait(false);
    }
}
