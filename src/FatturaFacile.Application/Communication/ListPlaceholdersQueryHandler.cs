// <copyright file="ListPlaceholdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ListPlaceholdersQuery"/>.</summary>
/// <param name="translator">The translator.</param>
public sealed class ListPlaceholdersQueryHandler(ITranslator translator) : IRequestHandler<ListPlaceholdersQuery, IReadOnlyList<PlaceholderDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PlaceholderDto>> Handle(ListPlaceholdersQuery request, CancellationToken cancellationToken) => HandleCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<PlaceholderDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        List<PlaceholderDto> entries = [];
        foreach (var (name, group, sample) in CommunicationPlaceholders.Catalogue)
        {
            var key = "communication.placeholders." + name;
            var description = await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false);
            entries.Add(new PlaceholderDto(name, group, sample, description ?? name));
        }

        return entries;
    }
}
