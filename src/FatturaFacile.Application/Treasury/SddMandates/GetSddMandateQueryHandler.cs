// <copyright file="GetSddMandateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Reads a mandate.</summary>
/// <param name="store">The mandate reader and log.</param>
public sealed class GetSddMandateQueryHandler(SddMandateStore store) : IRequestHandler<GetSddMandateQuery, SddMandateDto>
{
    /// <inheritdoc/>
    public Task<SddMandateDto> Handle(GetSddMandateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddMandateDto> HandleCoreAsync(GetSddMandateQuery request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
