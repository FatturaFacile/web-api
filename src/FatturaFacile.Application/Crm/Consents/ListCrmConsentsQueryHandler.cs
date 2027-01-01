// <copyright file="ListCrmConsentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>Handles <see cref="ListCrmConsentsQuery"/>.</summary>
/// <param name="consents">The register.</param>
public sealed class ListCrmConsentsQueryHandler(CrmConsentService consents) : IRequestHandler<ListCrmConsentsQuery, CrmConsentsDto>
{
    /// <inheritdoc/>
    public Task<CrmConsentsDto> Handle(ListCrmConsentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmConsentsDto> HandleCoreAsync(ListCrmConsentsQuery request, CancellationToken cancellationToken)
    {
        var history = await consents.HistoryAsync(request.ContactId, request.LeadId, cancellationToken).ConfigureAwait(false);
        return new CrmConsentsDto(CrmConsentService.Effective(history), history);
    }
}
