// <copyright file="GetContactHierarchyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Handles <see cref="GetContactHierarchyQuery"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="walker">The hierarchy walker.</param>
public sealed class GetContactHierarchyQueryHandler(IRepository<Contact> contacts, ContactHierarchyWalker walker)
    : IRequestHandler<GetContactHierarchyQuery, ContactHierarchyDto>
{
    /// <inheritdoc/>
    public Task<ContactHierarchyDto> Handle(GetContactHierarchyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.ContactId, cancellationToken);
    }

    private async Task<ContactHierarchyDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), id);
        var ancestors = await walker.AncestorsAsync(contact, cancellationToken).ConfigureAwait(false);
        var tree = await walker.TreeAsync(contact, cancellationToken).ConfigureAwait(false);
        return new ContactHierarchyDto(
            [.. ancestors.Select(a => new ContactSummaryDto(a.Id, a.DisplayName, a.Type, a.Country, a.ParentId, a.HierarchyType))],
            tree);
    }
}
