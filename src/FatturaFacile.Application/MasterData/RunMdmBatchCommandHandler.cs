// <copyright file="RunMdmBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Handles <see cref="RunMdmBatchCommand"/>; returns the candidates queued.</summary>
/// <param name="partners">The partners.</param>
/// <param name="contacts">The partner repository.</param>
/// <param name="candidates">The queue.</param>
/// <param name="registries">The registries.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunMdmBatchCommandHandler(
    PartnerDirectory partners,
    IRepository<Contact> contacts,
    IRepository<DuplicateCandidate> candidates,
    IBusinessRegistrySearch registries,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RunMdmBatchCommand, int>
{
    private const int MaxBlockSize = 200;

    /// <inheritdoc/>
    public Task<int> Handle(RunMdmBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IEnumerable<string> BlockKeys(PartnerSignature s)
    {
        foreach (var vat in s.VatKeys)
        {
            yield return "v:" + vat;
        }

        if (s.TaxCode is { } tax)
        {
            yield return "t:" + tax;
        }

        if (s.Iban is { } iban)
        {
            yield return "i:" + iban;
        }

        if (s.Email is { } email)
        {
            yield return "e:" + email;
        }

        if (s.Domain is { } domain)
        {
            yield return "d:" + domain;
        }

        if (s.Phone is { } phone)
        {
            yield return "p:" + phone;
        }

        if (s.Phonetic.Length > 0)
        {
            yield return "s:" + s.Phonetic;
        }

        if (s.Name.Length >= 4)
        {
            yield return "n:" + s.Name[..4];
        }
    }

    private async Task<int> HandleCoreAsync(RunMdmBatchCommand request, CancellationToken cancellationToken)
    {
        var stored = await partners.LiveAsync(cancellationToken).ConfigureAwait(false);
        if (request.Enrich)
        {
            foreach (var contact in stored)
            {
                await EnrichAsync(contact, cancellationToken).ConfigureAwait(false);
            }
        }

        var queued = request.ScanDuplicates ? await ScanAsync(stored, cancellationToken).ConfigureAwait(false) : 0;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return queued;
    }

    private async Task EnrichAsync(Contact contact, CancellationToken cancellationToken)
    {
        var vatScope = string.Equals(contact.Country, "IT", StringComparison.Ordinal) ? "it" : "eu";
        var (term, type, scope) = contact.UidNumber is { } uid ? (uid, "swiss_uid", "ch") : (contact.VatNumber, "vat", vatScope);
        if (term is null)
        {
            return;
        }

        var outcome = await registries.SearchAsync(new RegistrySearchRequest(term, type, scope, contact.Country, Canton: null, Limit: 1), cancellationToken).ConfigureAwait(false);
        if (outcome.Results.Count == 0)
        {
            return;
        }

        var result = outcome.Results[0];
        contact.SetRegistry(
            result.RegistrySource,
            result.ReaNumberAndProvince ?? contact.ReaNumberProvince,
            result.ShareCapital ?? contact.ShareCapital,
            result.LegalForm,
            result.VatActiveStatus,
            clock.UtcNow);
        contacts.Update(contact);
    }

    private async Task<int> ScanAsync(IReadOnlyList<Contact> stored, CancellationToken cancellationToken)
    {
        var signatures = stored.ToDictionary(c => c.Id, PartnerSignature.From);
        var known = (await candidates.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Select(c => c.Fingerprint)
            .ToHashSet(StringComparer.Ordinal);
        var blocks = signatures.SelectMany(p => BlockKeys(p.Value).Select(k => (Key: k, p.Key)))
            .GroupBy(p => p.Key, p => p.Item2, StringComparer.Ordinal);
        var queued = 0;
        foreach (var block in blocks)
        {
            var ids = block.Distinct().Order().Take(MaxBlockSize).ToList();
            for (var i = 0; i < ids.Count; i++)
            {
                for (var j = i + 1; j < ids.Count; j++)
                {
                    var fingerprint = CandidateFingerprint.Pair(ids[i], ids[j]);
                    var score = known.Contains(fingerprint) ? null : DuplicateMatcher.Score(signatures[ids[i]], signatures[ids[j]]);
                    if (score is null || score.Percentage < DuplicateMatcher.QueueThreshold)
                    {
                        continue;
                    }

                    _ = known.Add(fingerprint);
                    await candidates.AddAsync(
                        new DuplicateCandidate
                        {
                            ExistingPartnerId = ids[i],
                            OtherPartnerId = ids[j],
                            SimilarityScore = score.Percentage,
                            MatchReasons = MdmJson.Write(score.Reasons),
                            Fingerprint = fingerprint,
                        },
                        cancellationToken).ConfigureAwait(false);
                    queued++;
                }
            }
        }

        return queued;
    }
}
