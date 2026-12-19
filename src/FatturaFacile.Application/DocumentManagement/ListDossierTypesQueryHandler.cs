// <copyright file="ListDossierTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListDossierTypesQuery"/>: the dossiers are the records a document can be linked to.</summary>
/// <param name="targets">The records a document can be linked to.</param>
public sealed class ListDossierTypesQueryHandler(DmsLinkTargets targets)
    : IRequestHandler<ListDossierTypesQuery, IReadOnlyList<DmsDossierTypeDto>>
{
    /// <summary>The prefix of the translation keys of the type names.</summary>
    public const string LabelKeyPrefix = "dms.dossier_type.";

    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsDossierTypeDto>> Handle(ListDossierTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        IReadOnlyList<DmsDossierTypeDto> result = [.. targets.Types.Order(StringComparer.Ordinal).Select(t => new DmsDossierTypeDto(t, LabelKeyPrefix + t))];
        return Task.FromResult(result);
    }
}
