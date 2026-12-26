// <copyright file="ReorderCustomFieldDefinitionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="ReorderCustomFieldDefinitionsCommand"/>.</summary>
/// <param name="store">The definitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReorderCustomFieldDefinitionsCommandHandler(ICustomFieldDefinitionStore store, IUnitOfWork unitOfWork) : IRequestHandler<ReorderCustomFieldDefinitionsCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ReorderCustomFieldDefinitionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(ReorderCustomFieldDefinitionsCommand request, CancellationToken cancellationToken)
    {
        var rows = await store.ListAsync(request.EntityType, withArchived: false, cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(d => d.Id);
        for (var index = 0; index < request.Items.Count; index++)
        {
            var item = request.Items[index];
            if (item.Id is not { } id || !byId.TryGetValue(id, out var definition))
            {
                continue;
            }

            definition.Position = item.Position.Value ?? index;
            definition.TabKey = item.TabKey.HasValue ? item.TabKey.Value : definition.TabKey;
            definition.SectionKey = item.SectionKey.HasValue ? item.SectionKey.Value : definition.SectionKey;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
