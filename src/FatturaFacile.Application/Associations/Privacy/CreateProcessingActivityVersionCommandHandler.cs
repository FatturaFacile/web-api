// <copyright file="CreateProcessingActivityVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="CreateProcessingActivityVersionCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="activities">The processing activities.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateProcessingActivityVersionCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationProcessingActivity> activities,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateProcessingActivityVersionCommand, ProcessingActivityDto>
{
    /// <inheritdoc/>
    public Task<ProcessingActivityDto> Handle(CreateProcessingActivityVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProcessingActivityDto> HandleCoreAsync(CreateProcessingActivityVersionCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var source = await ProcessingActivityLookup.RequireAsync(activities, request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(source.Status, AssociationProcessingActivity.DraftStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_privacy.activity_is_draft", "This version is still a draft.");
        }

        var family = await activities.ListAsync(a => a.FamilyId == source.FamilyId, cancellationToken).ConfigureAwait(false);
        if (family.Any(a => string.Equals(a.Status, AssociationProcessingActivity.DraftStatus, StringComparison.Ordinal)))
        {
            throw AssociationErrors.Conflict("association_privacy.draft_exists", "A draft of this processing activity already exists.");
        }

        // The unique index on the family and version refuses the second of two concurrent drafts.
        var draft = new AssociationProcessingActivity
        {
            FamilyId = source.FamilyId,
            Version = family.Max(a => a.Version) + 1,
            PreviousVersionId = source.Id,
            Name = source.Name,
            Description = source.Description,
            DataSubjects = source.DataSubjects,
            DataCategories = source.DataCategories,
            SpecialCategories = source.SpecialCategories,
            Purposes = source.Purposes,
            LegalBases = source.LegalBases,
            CollectionMethods = source.CollectionMethods,
            Storage = source.Storage,
            Retention = source.Retention,
            Recipients = source.Recipients,
            TransfersOutsideEu = source.TransfersOutsideEu,
            SecurityMeasures = source.SecurityMeasures,
            EndOfProcessing = source.EndOfProcessing,
        };
        await activities.AddAsync(draft, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProcessingActivityDto>(draft);
    }
}
