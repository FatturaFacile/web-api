// <copyright file="RecordConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="RecordConsentCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="consents">The consents.</param>
/// <param name="activities">The processing activities.</param>
/// <param name="members">The people.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class RecordConsentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationConsent> consents,
    IRepository<AssociationProcessingActivity> activities,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ISecretProtector protector,
    TimeProvider timeProvider)
    : IRequestHandler<RecordConsentCommand, ConsentDto>
{
    /// <inheritdoc/>
    public Task<ConsentDto> Handle(RecordConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ValidationException Missing(string field) =>
        new([new ValidationFailure(field, "The selected value does not exist.")]);

    private async Task<ConsentDto> HandleCoreAsync(RecordConsentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var activityId = request.ActivityId!.Value;
        var activity = await activities.GetByIdAsync(activityId, cancellationToken).ConfigureAwait(false)
            ?? throw Missing("activity_id");
        if (request.MemberId is { } memberId && !await members.AnyAsync(m => m.Id == memberId, cancellationToken).ConfigureAwait(false))
        {
            throw Missing("member_id");
        }

        if (request.ContactId is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw Missing("contact_id");
        }

        if (activity.LegalBases?.Contains("consent", StringComparer.Ordinal) != true)
        {
            throw AssociationErrors.RuleViolation("association_privacy.consent_not_the_basis", "This processing activity is not based on consent.");
        }

        var consent = new AssociationConsent
        {
            MemberId = request.MemberId,
            ContactId = request.ContactId,
            ActivityId = activityId,
            Purpose = request.Purpose!,
            Method = request.Method!,
            TextVersion = request.TextVersion!,
            ProofProtected = protector.Protect(request.Proof!),
            ProofHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(request.Proof!))),
            GivenAt = (request.GivenAt ?? timeProvider.GetUtcNow()).UtcDateTime,
            RecordedBy = currentUser.UserId,
        };
        await consents.AddAsync(consent, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ConsentDto>(consent) with { Proof = request.Proof };
    }
}
