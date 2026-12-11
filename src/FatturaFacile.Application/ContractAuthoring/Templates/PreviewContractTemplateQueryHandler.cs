// <copyright file="PreviewContractTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Immutable;
using System.Text.Json;
using FatturaFacile.Application.ContractAuthoring.Common;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Handles <see cref="PreviewContractTemplateQuery"/>: the text the template assembles into with the given values, stored nowhere.
/// </summary>
/// <param name="book">The template book.</param>
/// <param name="assembler">The template assembler.</param>
public sealed class PreviewContractTemplateQueryHandler(ContractTemplateBook book, ContractTemplateAssembler assembler)
    : IRequestHandler<PreviewContractTemplateQuery, ContractTemplatePreviewDto>
{
    /// <inheritdoc/>
    public Task<ContractTemplatePreviewDto> Handle(PreviewContractTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Text(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString(),
        JsonValueKind.Number => value.GetRawText(),
        JsonValueKind.True => "1",
        JsonValueKind.False => string.Empty,
        JsonValueKind.Null => null,
        JsonValueKind.Object => null,
        JsonValueKind.Array => null,
        JsonValueKind.Undefined => null,
        _ => null,
    };

    private async Task<ContractTemplatePreviewDto> HandleCoreAsync(PreviewContractTemplateQuery query, CancellationToken cancellationToken)
    {
        var template = await book.RequireAsync(query.Id, cancellationToken).ConfigureAwait(false);
        var given = query.Variables ?? ImmutableDictionary<string, JsonElement>.Empty;
        var values = given.ToDictionary(pair => pair.Key, pair => Text(pair.Value), StringComparer.Ordinal);
        IReadOnlyCollection<Guid> include = query.IncludeOptional ?? [];
        var ranks = query.FallbackRanks ?? ImmutableDictionary<Guid, int>.Empty;
        var body = await assembler.AssembleAsync(template, values, include, ranks, cancellationToken).ConfigureAwait(false);
        return new ContractTemplatePreviewDto(body);
    }
}
