// <copyright file="GetRecordTranslationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="GetRecordTranslationsQuery"/>.</summary>
/// <param name="store">The store.</param>
public sealed class GetRecordTranslationsQueryHandler(RecordTranslationStore store) : IRequestHandler<GetRecordTranslationsQuery, RecordTranslationsDto>
{
    /// <inheritdoc/>
    public Task<RecordTranslationsDto> Handle(GetRecordTranslationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecordTranslationsDto> HandleCoreAsync(GetRecordTranslationsQuery request, CancellationToken cancellationToken)
    {
        _ = await store.RequireAsync(request.Resource, request.Id, cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(request.Resource, request.Id, cancellationToken).ConfigureAwait(false);
    }
}
