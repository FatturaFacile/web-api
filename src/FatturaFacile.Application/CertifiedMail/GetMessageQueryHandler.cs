// <copyright file="GetMessageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="GetMessageQuery"/>.
/// </summary>
/// <param name="views">The views.</param>
public sealed class GetMessageQueryHandler(
    CertifiedMailViews views)
    : IRequestHandler<GetMessageQuery, MessageDetailDto>
{
    /// <inheritdoc/>
    public Task<MessageDetailDto> Handle(GetMessageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return views.DetailAsync(request.Id, cancellationToken);
    }
}
