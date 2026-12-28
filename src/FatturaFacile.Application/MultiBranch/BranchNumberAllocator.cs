// <copyright file="BranchNumberAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Takes the next number of a sequence. Call it inside a transaction.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="branches">The branches.</param>
/// <param name="activities">The separate activities.</param>
/// <param name="scope">The company and branch scope.</param>
/// <param name="jurisdiction">The jurisdiction of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BranchNumberAllocator(
    IRepository<SectionalDocumentSequence> sequences,
    IRepository<Branch> branches,
    IRepository<SeparateVatActivityArt36> activities,
    ICompanyBranchProvider scope,
    MultiBranchJurisdiction jurisdiction,
    IUnitOfWork unitOfWork)
{
    /// <summary>Finds the oldest sequence of a branch for a document type, year and separate activity.</summary>
    /// <param name="branchId">The branch.</param>
    /// <param name="documentType">The document type.</param>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="activityId">The separate activity; <see langword="null"/> for the sequences without one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sequence identifier.</returns>
    /// <exception cref="EntityNotFoundException">There is no such sequence.</exception>
    public async Task<Guid> FindAsync(Guid branchId, string documentType, int fiscalYear, Guid? activityId, CancellationToken cancellationToken)
    {
        var found = await sequences.ListAsync(
            s => s.BranchId == branchId && s.DocumentType == documentType && s.FiscalYear == fiscalYear && s.SeparateVatActivityArt36Id == activityId,
            cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found.OrderBy(s => s.CreatedAt).ThenBy(s => s.Id).First().Id : throw MultiBranchErrors.SequenceNotFound();
    }

    /// <summary>Takes the next number of a sequence.</summary>
    /// <param name="sequenceId">The sequence.</param>
    /// <param name="documentDate">The date of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    /// <exception cref="EntityNotFoundException">The sequence does not exist.</exception>
    /// <exception cref="ForbiddenAccessException">The user cannot work on the branch.</exception>
    /// <exception cref="ConflictException">The branch is inactive, the date is too early or another operation moved the counter.</exception>
    /// <exception cref="FieldRuleViolationException">The date is outside the fiscal year or the pattern cannot be rendered.</exception>
    public async Task<AllocatedNumberDto> AllocateAsync(Guid sequenceId, DateOnly documentDate, CancellationToken cancellationToken)
    {
        var sequence = await sequences.GetByIdAsync(sequenceId, cancellationToken).ConfigureAwait(false) ?? throw MultiBranchErrors.SequenceNotFound();
        var branch = await branches.GetByIdAsync(sequence.BranchId, cancellationToken).ConfigureAwait(false);
        if (branch is not { IsActive: true })
        {
            throw MultiBranchErrors.BranchInactive();
        }

        if (!scope.Branches.CanAccess(branch.Id))
        {
            throw MultiBranchErrors.ActiveBranchForbidden();
        }

        var activity = sequence.SeparateVatActivityArt36Id is { } activityId
            ? await activities.GetByIdAsync(activityId, cancellationToken).ConfigureAwait(false)
            : null;
        var previous = sequence.CurrentLastNumber;
        var lastNumber = SequencePattern.TryRender(sequence.PrefixPattern, sequence.FiscalYear, branch.BranchCode, activity?.ActivityCode, previous, sequence.PaddingLength) ?? "-";
        ChronologicalContinuity.Ensure(sequence.StrictChronologicalLock, sequence.LastIssuedDocumentDate, documentDate, lastNumber, sequence.FiscalYear);

        var number = previous + 1;
        var formatted = SequencePattern.Render(sequence.PrefixPattern, sequence.FiscalYear, branch.BranchCode, activity?.ActivityCode, number, sequence.PaddingLength);
        sequence.CurrentLastNumber = number;
        if (sequence.LastIssuedDocumentDate is not { } newest || documentDate > newest)
        {
            sequence.LastIssuedDocumentDate = documentDate;
        }

        sequences.Update(sequence);
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ConflictException)
        {
            // The counter is the concurrency token: another allocation took the number first.
            throw MultiBranchErrors.SequenceConflict();
        }

        var swiss = await jurisdiction.IsSwissAsync(cancellationToken).ConfigureAwait(false);
        return new AllocatedNumberDto
        {
            SequenceId = sequence.Id,
            BranchId = branch.Id,
            BranchCode = branch.BranchCode,
            DocumentType = sequence.DocumentType,
            FiscalYear = sequence.FiscalYear,
            Number = number,
            FormattedNumber = formatted,
            DocumentDate = documentDate,
            SdiSeriesCode = sequence.SdiSeriesCode,
            DocumentTypeCode = swiss ? null : SequenceRules.DocumentTypeCode(sequence.DocumentType),
            ActivityCode = activity?.ActivityCode,
        };
    }
}
