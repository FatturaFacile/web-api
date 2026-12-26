// <copyright file="DetectDuplicatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Handles <see cref="DetectDuplicatesCommand"/>.</summary>
/// <param name="partners">The partners.</param>
/// <param name="candidates">The queue.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DetectDuplicatesCommandHandler(
    PartnerDirectory partners,
    IRepository<DuplicateCandidate> candidates,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<DetectDuplicatesCommand, IReadOnlyList<DuplicateMatchDto>>
{
    private const int MaxMatches = 20;

    /// <inheritdoc/>
    public Task<IReadOnlyList<DuplicateMatchDto>> Handle(DetectDuplicatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Payload(DetectDuplicatesCommand c)
    {
        var fields = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["company_name"] = c.CompanyName,
            ["first_name"] = c.FirstName,
            ["last_name"] = c.LastName,
            ["vat_number"] = c.VatNumber,
            ["uid_number"] = c.UidNumber,
            ["fiscal_code"] = c.FiscalCode,
            ["iban"] = PartnerText.MaskIban(c.Iban),
            ["email"] = c.Email,
            ["phone"] = c.Phone,
            ["type"] = c.Type,
            ["country"] = c.Country,
        };
        return MdmJson.Write(fields.Where(p => p.Value is not null).ToDictionary(StringComparer.Ordinal));
    }

    private async Task<IReadOnlyList<DuplicateMatchDto>> HandleCoreAsync(DetectDuplicatesCommand request, CancellationToken cancellationToken)
    {
        var incoming = PartnerSignature.From(request);
        var stored = await partners.LiveAsync(cancellationToken).ConfigureAwait(false);
        var found = stored
            .Where(c => c.Id != request.ExcludePartnerId)
            .Select(c => (Contact: c, Score: DuplicateMatcher.Score(incoming, PartnerSignature.From(c))))
            .Where(m => m.Score.Percentage >= DuplicateMatcher.ReportThreshold)
            .OrderByDescending(m => m.Score.Percentage)
            .ThenByDescending(m => m.Score.NameSimilarity)
            .ThenBy(m => m.Contact.Id)
            .Take(MaxMatches)
            .ToList();
        var queued = request.Persist == true
            ? await QueueAsync(request, stored, found, cancellationToken).ConfigureAwait(false)
            : [];
        return [.. found.Select(m => Match(m.Contact, m.Score, queued))];
    }

    private DuplicateMatchDto Match(Contact contact, DuplicateScore score, Dictionary<Guid, Guid> queued)
    {
        var summary = mapper.Map<PartnerSummaryDto>(contact);
        var candidate = queued.TryGetValue(contact.Id, out var id) ? id : (Guid?)null;
        return new DuplicateMatchDto(summary, score.Percentage, score.Reasons, score.NameSimilarity, candidate);
    }

    private async Task<Dictionary<Guid, Guid>> QueueAsync(
        DetectDuplicatesCommand request,
        IReadOnlyList<Contact> stored,
        List<(Contact Contact, DuplicateScore Score)> found,
        CancellationToken cancellationToken)
    {
        var other = request.ExcludePartnerId is { } excluded && stored.Any(c => c.Id == excluded) ? excluded : (Guid?)null;
        var payload = Payload(request);
        var result = new Dictionary<Guid, Guid>();
        foreach (var (contact, score) in found)
        {
            var fingerprint = other is { } saved ? CandidateFingerprint.Pair(contact.Id, saved) : CandidateFingerprint.Incoming(contact.Id, payload);
            var existing = await candidates.ListAsync(c => c.Fingerprint == fingerprint, cancellationToken).ConfigureAwait(false);
            if (existing.Count > 0)
            {
                result[contact.Id] = existing[0].Id;
                continue;
            }

            var candidate = new DuplicateCandidate
            {
                ExistingPartnerId = contact.Id,
                OtherPartnerId = other,
                IncomingPayload = payload,
                SimilarityScore = score.Percentage,
                MatchReasons = MdmJson.Write(score.Reasons),
                Source = MdmVocabulary.PreSave,
                Fingerprint = fingerprint,
            };
            await candidates.AddAsync(candidate, cancellationToken).ConfigureAwait(false);
            result[contact.Id] = candidate.Id;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
