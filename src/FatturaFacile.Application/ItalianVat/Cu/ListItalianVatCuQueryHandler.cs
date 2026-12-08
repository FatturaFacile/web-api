// <copyright file="ListItalianVatCuQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Handles <see cref="ListItalianVatCuQuery"/>.
/// </summary>
/// <param name="reader">The reader.</param>
public sealed class ListItalianVatCuQueryHandler(ItalianVatCuReader reader) : IRequestHandler<ListItalianVatCuQuery, IReadOnlyList<ItalianVatCuDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ItalianVatCuDto>> Handle(ListItalianVatCuQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatCuDto>> HandleCoreAsync(ListItalianVatCuQuery query, CancellationToken cancellationToken)
    {
        var rows = await reader.ListAsync(query.Year, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(ItalianVatCuDto.From)];
    }
}
