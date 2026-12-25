// <copyright file="GetRecipientQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="GetRecipientQuery"/>.</summary>
/// <param name="records">The recipients.</param>
/// <param name="views">The responses.</param>
public sealed class GetRecipientQueryHandler(RecipientRecords records, RecipientViews views) : IRequestHandler<GetRecipientQuery, RecipientDto>
{
    /// <inheritdoc/>
    public Task<RecipientDto> Handle(GetRecipientQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecipientDto> HandleCoreAsync(GetRecipientQuery request, CancellationToken cancellationToken)
    {
        var profile = await records.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(profile, cancellationToken).ConfigureAwait(false);
    }
}
