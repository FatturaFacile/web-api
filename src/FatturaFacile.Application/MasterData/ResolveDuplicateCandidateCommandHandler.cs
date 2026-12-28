// <copyright file="ResolveDuplicateCandidateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Handles <see cref="ResolveDuplicateCandidateCommand"/>.</summary>
/// <param name="candidates">The queue.</param>
/// <param name="contacts">The partners.</param>
/// <param name="merger">The merger.</param>
/// <param name="partners">The partner projections.</param>
/// <param name="user">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResolveDuplicateCandidateCommandHandler(
    IRepository<DuplicateCandidate> candidates,
    IRepository<Contact> contacts,
    PartnerMerger merger,
    PartnerDirectory partners,
    ICurrentUserService user,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ResolveDuplicateCandidateCommand, DuplicateCandidateDto>
{
    /// <inheritdoc/>
    public Task<DuplicateCandidateDto> Handle(ResolveDuplicateCandidateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DuplicateCandidateDto> HandleCoreAsync(ResolveDuplicateCandidateCommand request, CancellationToken cancellationToken)
    {
        var candidate = await candidates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw MdmErrors.CandidateNotFound();
        if (!string.Equals(candidate.ResolutionAction, MdmVocabulary.Pending, StringComparison.Ordinal))
        {
            throw MdmErrors.CandidateResolved();
        }

        if (string.Equals(request.Action, MdmVocabulary.Merge, StringComparison.Ordinal))
        {
            await MergeAsync(candidate, request, cancellationToken).ConfigureAwait(false);
        }

        candidate.ResolutionAction = request.Action!;
        candidate.ResolvedByUserId = user.UserId;
        candidate.ResolvedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await partners.CandidatesAsync([candidate], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task MergeAsync(DuplicateCandidate candidate, ResolveDuplicateCandidateCommand request, CancellationToken cancellationToken)
    {
        var survivor = request.SurvivorPartnerId!.Value;
        if (candidate.OtherPartnerId is { } other)
        {
            if (survivor != candidate.ExistingPartnerId && survivor != other)
            {
                throw MdmErrors.SurvivorInvalid();
            }

            var absorbed = survivor == other ? candidate.ExistingPartnerId : other;
            _ = await merger.MergeAsync(survivor, [absorbed], request.FieldResolutions, cancellationToken).ConfigureAwait(false);
            return;
        }

        // The incoming record was never stored: its values only fill the blanks of the existing partner.
        if (survivor != candidate.ExistingPartnerId)
        {
            throw MdmErrors.SurvivorInvalid();
        }

        var contact = await contacts.GetByIdAsync(survivor, cancellationToken).ConfigureAwait(false)
            ?? throw MdmErrors.PartnerNotFound("survivor_partner_id");
        var incoming = MdmJson.Read<Dictionary<string, string?>>(candidate.IncomingPayload);
        var values = PartnerFields.Read(contact);
        foreach (var (field, value) in incoming)
        {
            // The stored bank account is masked and the country is always set, so neither is taken over.
            if (field is not ("iban" or "country") && values.TryGetValue(field, out var current) && string.IsNullOrWhiteSpace(current))
            {
                values[field] = value;
            }
        }

        PartnerFields.Write(contact, values);
    }
}
