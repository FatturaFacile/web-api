// <copyright file="SaveSequenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="SaveSequenceCommand"/>.</summary>
/// <param name="records">The sequences the user may work on.</param>
/// <param name="sequences">The sequences.</param>
/// <param name="branches">The branches.</param>
/// <param name="activities">The separate activities.</param>
/// <param name="scope">The company and branch scope.</param>
/// <param name="jurisdiction">The jurisdiction of the tenant.</param>
/// <param name="views">The sequence views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSequenceCommandHandler(
    SequenceRecords records,
    IRepository<SectionalDocumentSequence> sequences,
    IRepository<Branch> branches,
    IRepository<SeparateVatActivityArt36> activities,
    ICompanyBranchProvider scope,
    MultiBranchJurisdiction jurisdiction,
    SequenceViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveSequenceCommand, SectionalSequenceDto>
{
    /// <inheritdoc/>
    public Task<SectionalSequenceDto> Handle(SaveSequenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureUnlocked(SaveSequenceCommand request, SectionalDocumentSequence sequence)
    {
        if (request.BranchId.HasValue && request.BranchId.Value != sequence.BranchId)
        {
            throw MultiBranchErrors.SequenceInUse("branch_id");
        }

        if (request.DocumentType.HasValue && !string.Equals(request.DocumentType.Value, sequence.DocumentType, StringComparison.Ordinal))
        {
            throw MultiBranchErrors.SequenceInUse("document_type");
        }

        if (request.FiscalYear.HasValue && request.FiscalYear.Value != sequence.FiscalYear)
        {
            throw MultiBranchErrors.SequenceInUse("fiscal_year");
        }

        if (request.PrefixPattern.HasValue && !string.Equals(request.PrefixPattern.Value, sequence.PrefixPattern, StringComparison.Ordinal))
        {
            throw MultiBranchErrors.SequenceInUse("prefix_pattern");
        }

        if (request.SeparateVatActivityArt36Id.HasValue && request.SeparateVatActivityArt36Id.Value != sequence.SeparateVatActivityArt36Id)
        {
            throw MultiBranchErrors.SequenceInUse("separate_vat_activity_art36_id");
        }
    }

    private static void Apply(SaveSequenceCommand request, SectionalDocumentSequence sequence)
    {
        sequence.BranchId = request.BranchId.Value ?? sequence.BranchId;
        sequence.SeparateVatActivityArt36Id = request.SeparateVatActivityArt36Id.Or(sequence.SeparateVatActivityArt36Id);
        sequence.DocumentType = request.DocumentType.Value ?? sequence.DocumentType;
        sequence.FiscalYear = request.FiscalYear.Value ?? sequence.FiscalYear;
        sequence.PrefixPattern = request.PrefixPattern.Value ?? sequence.PrefixPattern;
        sequence.PaddingLength = request.PaddingLength.Value ?? sequence.PaddingLength;
        sequence.StrictChronologicalLock = request.StrictChronologicalLock.Value ?? sequence.StrictChronologicalLock;
        if (request.SdiSeriesCode.HasValue)
        {
            sequence.SdiSeriesCode = string.IsNullOrWhiteSpace(request.SdiSeriesCode.Value) ? null : request.SdiSeriesCode.Value.Trim().ToUpperInvariant();
        }
    }

    private async Task<SectionalSequenceDto> HandleCoreAsync(SaveSequenceCommand request, CancellationToken cancellationToken)
    {
        var existing = request.Id is { } id ? await records.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (existing is { CurrentLastNumber: > 0 })
        {
            EnsureUnlocked(request, existing);
        }

        var sequence = existing ?? new SectionalDocumentSequence();
        Apply(request, sequence);
        await EnsureCompliantAsync(sequence, cancellationToken).ConfigureAwait(false);

        if (existing is null)
        {
            await sequences.AddAsync(sequence, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            sequences.Update(sequence);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(sequence, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureCompliantAsync(SectionalDocumentSequence sequence, CancellationToken cancellationToken)
    {
        var branch = await branches.GetByIdAsync(sequence.BranchId, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("branch_id", "The selected branch id is invalid.");
        if (!scope.Branches.CanAccess(branch.Id))
        {
            throw MultiBranchErrors.BranchNotFound();
        }

        var activity = sequence.SeparateVatActivityArt36Id is { } activityId
            ? await activities.GetByIdAsync(activityId, cancellationToken).ConfigureAwait(false)
                ?? throw RequestValidationException.ForField("separate_vat_activity_art36_id", "The selected separate vat activity art36 id is invalid.")
            : null;
        var unknown = SequencePattern.UnknownTokens(sequence.PrefixPattern);
        if (unknown.Count > 0)
        {
            throw MultiBranchErrors.PatternTokenUnknown(string.Join(", ", unknown));
        }

        if (SequencePattern.UsesActivity(sequence.PrefixPattern) && activity is null)
        {
            throw MultiBranchErrors.PatternActivityMissing();
        }

        var own = sequence.Id;
        var type = sequence.DocumentType;
        var year = sequence.FiscalYear;
        var others = await sequences.ListAsync(s => s.DocumentType == type && s.FiscalYear == year && s.SdiSeriesCode != null && s.Id != own, cancellationToken).ConfigureAwait(false);
        var swiss = await jurisdiction.IsSwissAsync(cancellationToken).ConfigureAwait(false);
        if (SequenceRules.Validate(swiss, sequence, branch, activity, [.. others.Select(s => s.SdiSeriesCode!)]) is { } issue)
        {
            throw MultiBranchErrors.Compliance(issue);
        }

        var branchId = sequence.BranchId;
        var pattern = sequence.PrefixPattern;
        var same = await sequences.ListAsync(s => s.BranchId == branchId && s.PrefixPattern == pattern && s.Id != own, cancellationToken).ConfigureAwait(false);
        if (same.Any(s => string.Equals(s.DocumentType, type, StringComparison.Ordinal) && s.FiscalYear == year))
        {
            throw MultiBranchErrors.SequenceDuplicate();
        }
    }
}
