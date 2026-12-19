// <copyright file="DmsContactLinkTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Links a document to a customer or supplier.</summary>
/// <param name="contacts">The contacts.</param>
public sealed class DmsContactLinkTarget(IRepository<Contact> contacts) : IDmsLinkTarget
{
    /// <inheritdoc/>
    public string Type => "contact";

    /// <inheritdoc/>
    public async Task<string?> FindLabelAsync(Guid id, CancellationToken cancellationToken) =>
        (await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.DisplayName;
}
