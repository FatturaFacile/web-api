// <copyright file="ListPrintBindingFieldsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="ListPrintBindingFieldsQuery"/>.</summary>
/// <param name="tree">The binding field tree.</param>
public sealed class ListPrintBindingFieldsQueryHandler(PrintBindingFieldTree tree)
    : IRequestHandler<ListPrintBindingFieldsQuery, IReadOnlyList<PrintBindingCategoryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrintBindingCategoryDto>> Handle(ListPrintBindingFieldsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return tree.ForDocumentTypeAsync(string.IsNullOrWhiteSpace(request.Filter.DocumentType) ? null : request.Filter.DocumentType, cancellationToken);
    }
}
