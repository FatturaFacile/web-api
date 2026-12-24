// <copyright file="CustomsDeclarationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs;

/// <summary>Finds the declarations of the company and their lines.</summary>
/// <param name="declarations">The declarations.</param>
/// <param name="items">The lines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CustomsDeclarationStore(IRepository<CustomsDeclaration> declarations, IRepository<CustomsDeclarationItem> items, IMapper mapper)
{
    /// <summary>Sets the totals of a declaration to the sum of its lines.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="lines">Its lines.</param>
    public static void ApplyTotals(CustomsDeclaration declaration, IReadOnlyList<CustomsDeclarationItem> lines)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(lines);
        declaration.TotalGrossMass = lines.Sum(i => i.GrossMass);
        declaration.TotalNetMass = lines.Sum(i => i.NetMass);
        declaration.TotalStatisticalValue = lines.Sum(i => i.StatisticalValue);
        declaration.TotalVatValue = lines.Sum(i => i.VatValue ?? 0m);
        declaration.TotalPackages = lines.Sum(i => i.PackageQuantity);
    }

    /// <summary>Gets a tracked declaration.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The declaration.</returns>
    public Task<CustomsDeclaration> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>Gets a tracked declaration whose content can still change.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The declaration, not yet sent to customs.</returns>
    public Task<CustomsDeclaration> RequireEditableAsync(Guid id, CancellationToken cancellationToken) => RequireEditableCoreAsync(id, cancellationToken);

    /// <summary>Gets the lines of a declaration in order.</summary>
    /// <param name="declarationId">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<CustomsDeclarationItem>> ItemsAsync(Guid declarationId, CancellationToken cancellationToken) => ItemsCoreAsync(declarationId, cancellationToken);

    /// <summary>Removes the lines of a declaration and adds the new ones, numbered from 1.</summary>
    /// <param name="declarationId">The declaration.</param>
    /// <param name="replacements">The new lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines as they were stored.</returns>
    public Task<IReadOnlyList<CustomsDeclarationItem>> ReplaceItemsAsync(Guid declarationId, IReadOnlyList<CustomsDeclarationItem> replacements, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(replacements);
        return ReplaceItemsCoreAsync(declarationId, replacements, cancellationToken);
    }

    /// <summary>Adds a line to a declaration.</summary>
    /// <param name="item">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddItemAsync(CustomsDeclarationItem item, CancellationToken cancellationToken) => items.AddAsync(item, cancellationToken);

    /// <summary>Presents a declaration.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="lines">Its lines, or <see langword="null"/> to leave them out.</param>
    /// <returns>The presentation.</returns>
    public CustomsDeclarationDto Present(CustomsDeclaration declaration, IReadOnlyList<CustomsDeclarationItem>? lines)
    {
        var dto = mapper.Map<CustomsDeclarationDto>(declaration);
        return lines is null ? dto : dto.WithItems(mapper.Map<List<CustomsDeclarationItemDto>>(lines));
    }

    private async Task<CustomsDeclaration> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await declarations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.DeclarationNotFound();

    private async Task<CustomsDeclaration> RequireEditableCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var declaration = await RequireCoreAsync(id, cancellationToken).ConfigureAwait(false);
        return CustomsDeclarationStatuses.IsEditable(declaration.Status)
            ? declaration
            : throw CustomsErrors.DeclarationLocked(declaration.Status);
    }

    private async Task<IReadOnlyList<CustomsDeclarationItem>> ItemsCoreAsync(Guid declarationId, CancellationToken cancellationToken)
    {
        var found = await items.ListAsync(i => i.DeclarationId == declarationId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(i => i.LineNumber).ThenBy(i => i.Id)];
    }

    private async Task<IReadOnlyList<CustomsDeclarationItem>> ReplaceItemsCoreAsync(Guid declarationId, IReadOnlyList<CustomsDeclarationItem> replacements, CancellationToken cancellationToken)
    {
        foreach (var existing in await ItemsCoreAsync(declarationId, cancellationToken).ConfigureAwait(false))
        {
            var tracked = await items.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
            items.Remove(tracked!);
        }

        var number = 0;
        foreach (var line in replacements)
        {
            line.DeclarationId = declarationId;
            line.LineNumber = ++number;
            await items.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        return replacements;
    }
}
