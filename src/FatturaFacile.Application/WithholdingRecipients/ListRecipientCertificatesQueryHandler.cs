// <copyright file="ListRecipientCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="ListRecipientCertificatesQuery"/>.</summary>
/// <param name="records">The recipients.</param>
/// <param name="views">The responses.</param>
public sealed class ListRecipientCertificatesQueryHandler(RecipientRecords records, RecipientViews views)
    : IRequestHandler<ListRecipientCertificatesQuery, IReadOnlyList<RecipientCertificateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RecipientCertificateDto>> Handle(ListRecipientCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RecipientCertificateDto>> HandleCoreAsync(ListRecipientCertificatesQuery request, CancellationToken cancellationToken)
    {
        var profile = await records.RequireAsync(request.RecipientId, cancellationToken).ConfigureAwait(false);
        return await views.CertificatesAsync(profile.Id, cancellationToken).ConfigureAwait(false);
    }
}
