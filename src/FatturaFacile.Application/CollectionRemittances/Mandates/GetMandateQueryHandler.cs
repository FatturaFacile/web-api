// <copyright file="GetMandateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Handles <see cref="GetMandateQuery"/>.</summary>
/// <param name="store">The mandate reader.</param>
public sealed class GetMandateQueryHandler(MandateStore store) : IRequestHandler<GetMandateQuery, MandateDto>
{
    /// <inheritdoc/>
    public Task<MandateDto> Handle(GetMandateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MandateDto> HandleCoreAsync(GetMandateQuery request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return (await store.PresentAsync([mandate], cancellationToken).ConfigureAwait(false))[0];
    }
}
