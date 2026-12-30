// <copyright file="SequenceRecords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Reads the sequences of the branches the user may work on.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="scope">The company and branch scope.</param>
public sealed class SequenceRecords(IRepository<SectionalDocumentSequence> sequences, ICompanyBranchProvider scope)
{
    /// <summary>Gets a sequence of a branch the user may work on.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sequence.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The sequence does not exist or is out of scope.</exception>
    public async Task<SectionalDocumentSequence> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var sequence = await sequences.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return sequence is not null && scope.Branches.CanAccess(sequence.BranchId) ? sequence : throw MultiBranchErrors.SequenceNotFound();
    }
}
