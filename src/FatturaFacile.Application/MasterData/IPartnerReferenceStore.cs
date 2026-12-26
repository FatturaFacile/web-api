// <copyright file="IPartnerReferenceStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>The records of every module that point to a partner.</summary>
public interface IPartnerReferenceStore
{
    /// <summary>Counts the rows that point to the partners.</summary>
    /// <param name="partnerIds">The partners.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    public Task<IReadOnlyList<PartnerReferenceCount>> CountAsync(IReadOnlyList<Guid> partnerIds, CancellationToken cancellationToken);

    /// <summary>Changes the references to the survivor on the tracked rows; the caller saves and owns the transaction.</summary>
    /// <param name="request">The partners.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<PartnerRepointResult> RepointAsync(PartnerRepointRequest request, CancellationToken cancellationToken);
}
