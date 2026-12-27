// <copyright file="ListCollaborationRecordTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Handles <see cref="ListCollaborationRecordTypesQuery"/>.</summary>
/// <param name="records">The record types.</param>
/// <param name="translator">The translator.</param>
public sealed class ListCollaborationRecordTypesQueryHandler(CollaborationRecords records, ITranslator translator)
    : IRequestHandler<ListCollaborationRecordTypesQuery, IReadOnlyList<CollaborationRecordTypeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CollaborationRecordTypeDto>> Handle(ListCollaborationRecordTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<CollaborationRecordTypeDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        List<CollaborationRecordTypeDto> types = [];
        foreach (var source in await records.ReadableAsync(cancellationToken).ConfigureAwait(false))
        {
            types.Add(new CollaborationRecordTypeDto(source.Key, await translator.LabelOfAsync(source, cancellationToken).ConfigureAwait(false)));
        }

        return types;
    }
}
