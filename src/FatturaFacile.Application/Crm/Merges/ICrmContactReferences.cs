// <copyright file="ICrmContactReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Merges;

/// <summary>Moves the references every module holds on a contact to another contact.</summary>
public interface ICrmContactReferences
{
    /// <summary>Moves the references; issued documents keep the party they were issued to.</summary>
    /// <param name="fromContactId">The contact given up.</param>
    /// <param name="toContactId">The contact that remains.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was moved and kept.</returns>
    public Task<CrmContactReferenceMoves> MoveAsync(Guid fromContactId, Guid toContactId, CancellationToken cancellationToken);
}
