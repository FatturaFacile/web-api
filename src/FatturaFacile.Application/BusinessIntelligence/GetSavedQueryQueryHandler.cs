// <copyright file="GetSavedQueryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Reads one saved query.</summary>
/// <param name="queries">The saved queries.</param>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetSavedQueryQueryHandler(IRepository<BiSavedQuery> queries, BiAccess access, SavedQueryPresenter presenter)
    : IRequestHandler<GetSavedQueryQuery, SavedQueryDto>
{
    /// <inheritdoc />
    public Task<SavedQueryDto> Handle(GetSavedQueryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SavedQueryDto> HandleCoreAsync(GetSavedQueryQuery request, CancellationToken cancellationToken)
    {
        var query = await queries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SavedQueryNotFound();
        _ = await access.RequireViewAsync(query, BiVocabulary.SavedQueryResource, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(query, cancellationToken).ConfigureAwait(false);
    }
}
