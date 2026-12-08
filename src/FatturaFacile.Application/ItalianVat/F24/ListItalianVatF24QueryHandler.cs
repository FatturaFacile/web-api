// <copyright file="ListItalianVatF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Handles <see cref="ListItalianVatF24Query"/>.
/// </summary>
/// <param name="reader">The reader.</param>
public sealed class ListItalianVatF24QueryHandler(ItalianVatF24Reader reader) : IRequestHandler<ListItalianVatF24Query, IReadOnlyList<ItalianVatF24Dto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ItalianVatF24Dto>> Handle(ListItalianVatF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatF24Dto>> HandleCoreAsync(ListItalianVatF24Query query, CancellationToken cancellationToken)
    {
        var rows = await reader.ListAsync(query.Year, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(ItalianVatF24Dto.From)];
    }
}
