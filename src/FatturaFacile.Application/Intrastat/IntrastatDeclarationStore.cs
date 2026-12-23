// <copyright file="IntrastatDeclarationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Finds the declarations and the lines of the company.</summary>
/// <param name="declarations">The declarations.</param>
/// <param name="lines">The lines.</param>
public sealed class IntrastatDeclarationStore(IRepository<IntrastatDeclaration> declarations, IRepository<IntrastatDeclarationLine> lines)
{
    /// <summary>Puts a validated declaration back to draft, because what was validated is no longer what it holds.</summary>
    /// <param name="declaration">The declaration.</param>
    public static void ReopenIfValidated(IntrastatDeclaration declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        if (string.Equals(declaration.Status, IntrastatDeclarationStatuses.Validated, StringComparison.Ordinal))
        {
            declaration.Status = IntrastatDeclarationStatuses.Draft;
            declaration.ValidatedAt = null;
        }
    }

    /// <summary>Marks a declaration that passed the checks as validated.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="at">When it was validated.</param>
    public static void MarkValidated(IntrastatDeclaration declaration, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        declaration.Status = IntrastatDeclarationStatuses.Validated;
        declaration.ValidatedAt = at;
    }

    /// <summary>Gets a declaration of the company.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked declaration.</returns>
    public Task<IntrastatDeclaration> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, editable: false, cancellationToken);

    /// <summary>Gets a declaration of the company that can still be changed.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked declaration.</returns>
    public Task<IntrastatDeclaration> RequireEditableAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, editable: true, cancellationToken);

    /// <summary>Gets a line of a declaration.</summary>
    /// <param name="declarationId">The declaration.</param>
    /// <param name="lineId">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked line.</returns>
    public Task<IntrastatDeclarationLine> RequireLineAsync(Guid declarationId, Guid lineId, CancellationToken cancellationToken) =>
        RequireLineCoreAsync(declarationId, lineId, cancellationToken);

    /// <summary>Lists the lines of a declaration by section and number.</summary>
    /// <param name="declarationId">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<IntrastatDeclarationLine>> LinesOfAsync(Guid declarationId, CancellationToken cancellationToken) =>
        LinesCoreAsync(declarationId, cancellationToken);

    /// <summary>Gets the reference number after the highest one of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The next reference number.</returns>
    public Task<int> NextReferenceNumberAsync(CancellationToken cancellationToken) => NextCoreAsync(cancellationToken);

    /// <summary>Determines whether another declaration of the company has a reference number.</summary>
    /// <param name="referenceNumber">The reference number.</param>
    /// <param name="exceptId">The declaration that may keep it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when it is taken.</returns>
    public Task<bool> IsReferenceTakenAsync(int referenceNumber, Guid? exceptId, CancellationToken cancellationToken) =>
        declarations.AnyAsync(d => d.ReferenceNumber == referenceNumber && d.Id != exceptId, cancellationToken);

    private async Task<IntrastatDeclaration> RequireCoreAsync(Guid id, bool editable, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return declaration switch
        {
            not { IsDeleted: false } => throw IntrastatErrors.DeclarationNotFound(),
            _ when editable && !IntrastatDeclarationStatuses.IsEditable(declaration.Status) => throw IntrastatErrors.DeclarationLocked(),
            _ => declaration,
        };
    }

    private async Task<IntrastatDeclarationLine> RequireLineCoreAsync(Guid declarationId, Guid lineId, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false);
        return line is { IsDeleted: false } && line.DeclarationId == declarationId ? line : throw IntrastatErrors.LineNotFound();
    }

    private async Task<IReadOnlyList<IntrastatDeclarationLine>> LinesCoreAsync(Guid declarationId, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.DeclarationId == declarationId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(l => l.Section).ThenBy(l => l.LineNumber).ThenBy(l => l.Id)];
    }

    private async Task<int> NextCoreAsync(CancellationToken cancellationToken)
    {
        var all = await declarations.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return all.Count == 0 ? 1 : all.Max(d => d.ReferenceNumber) + 1;
    }
}
