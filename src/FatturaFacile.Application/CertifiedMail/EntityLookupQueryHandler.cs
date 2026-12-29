// <copyright file="EntityLookupQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="EntityLookupQuery"/>.
/// </summary>
/// <param name="entities">The records.</param>
public sealed class EntityLookupQueryHandler(
    EntityDirectory entities)
    : IRequestHandler<EntityLookupQuery, IReadOnlyList<EntityOptionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EntityOptionDto>> Handle(EntityLookupQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var type = request.Type is { } value && CertifiedMailVocabulary.EntityTypes.Contains(value, StringComparer.Ordinal)
            ? value
            : throw CertifiedMailErrors.EntityTypeInvalid();
        return entities.SearchAsync(type, request.Term ?? string.Empty, cancellationToken);
    }
}
