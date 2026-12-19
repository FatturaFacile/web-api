// <copyright file="PrintBindingFieldTree.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Builds the tree of the data-binding fields a template of a document type can use.</summary>
/// <param name="fields">The binding fields.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PrintBindingFieldTree(IRepository<TemplateDataBindingField> fields, IMapper mapper)
{
    /// <summary>Gets the fields by category.</summary>
    /// <param name="documentType">The document type, or <see langword="null"/> for every type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The categories that have fields, in display order.</returns>
    public async Task<IReadOnlyList<PrintBindingCategoryDto>> ForDocumentTypeAsync(string? documentType, CancellationToken cancellationToken)
    {
        var rows = documentType is null
            ? await fields.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)
            : await fields.ListAsync(f => f.DocumentType == PrintBindingCatalog.AllDocuments || f.DocumentType == documentType, cancellationToken).ConfigureAwait(false);

        // A standard path that applies to several document types is stored once per type: the tree lists it once.
        var unique = rows.OrderBy(f => f.FieldPath, StringComparer.Ordinal).ThenBy(f => f.Id).DistinctBy(f => f.FieldPath, StringComparer.Ordinal).ToList();
        return
        [
            .. PrintBindingCatalog.Categories
                .Select(category => (Category: category, Children: unique.Where(f => string.Equals(f.Category, category, StringComparison.Ordinal)).ToList()))
                .Where(group => group.Children.Count > 0)
                .Select(group => new PrintBindingCategoryDto
                {
                    Key = group.Category,
                    TranslationKey = "PRINTD.CAT." + group.Category,
                    Children = [.. group.Children.Select(mapper.Map<PrintBindingFieldDto>)],
                }),
        ];
    }
}
