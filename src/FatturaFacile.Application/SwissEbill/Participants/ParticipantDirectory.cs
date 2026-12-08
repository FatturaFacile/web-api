// <copyright file="ParticipantDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.SwissEbill.Participants;

/// <summary>
/// The cached participant directory of SIX Paynet / PostFinance (Laravel "ParticipantDirectoryService"). It asks with
/// the default issuer of the company.
/// </summary>
/// <param name="settings">The issuers.</param>
/// <param name="lookups">The cached answers.</param>
/// <param name="gateways">The gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="options">The installation settings.</param>
public sealed class ParticipantDirectory(
    EbillSettingStore settings,
    IRepository<EbillParticipantLookup> lookups,
    IEbillGatewayResolver gateways,
    ISecretProtector secrets,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IOptions<SwissEbillOptions> options)
{
    private static readonly JsonSerializerOptions Stored = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Looks an identifier up, reusing a fresh cached answer.
    /// </summary>
    /// <param name="criteria">The identifier.</param>
    /// <param name="forceRefresh">Whether the cache is ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The participant, or <see langword="null"/> when none matches.</returns>
    /// <exception cref="BusinessRuleViolationException">eBill is not enabled.</exception>
    /// <exception cref="EbillGatewayException">The directory cannot be asked.</exception>
    public Task<ParticipantRecord?> LookupAsync(ParticipantLookupCriteria criteria, bool forceRefresh, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        return LookupCoreAsync(criteria, forceRefresh, cancellationToken);
    }

    private static Dictionary<string, JsonElement> ToStored(ParticipantRecord record) =>
        JsonSerializer.SerializeToElement(record, Stored).Deserialize<Dictionary<string, JsonElement>>()!;

    private static ParticipantRecord? FromStored(IReadOnlyDictionary<string, JsonElement>? result) =>
        result is null ? null : JsonSerializer.SerializeToElement(result).Deserialize<ParticipantRecord>(Stored);

    private async Task<ParticipantRecord?> LookupCoreAsync(ParticipantLookupCriteria criteria, bool forceRefresh, CancellationToken cancellationToken)
    {
        var setting = await settings.FindDefaultAsync(cancellationToken).ConfigureAwait(false);
        if (setting is not { EbillEnabled: true })
        {
            throw new BusinessRuleViolationException(EbillErrors.EbillDisabled, "Swiss eBill is not enabled for this company.");
        }

        var key = criteria.CacheKey();
        var stored = await lookups.ListAsync(l => l.LookupType == criteria.Type && l.LookupKeyHash == key, cancellationToken).ConfigureAwait(false);
        var cached = stored.Count > 0 ? await lookups.GetByIdAsync(stored[0].Id, cancellationToken).ConfigureAwait(false) : null;
        var now = clock.UtcNow;
        if (!forceRefresh && cached?.IsFresh(now) == true)
        {
            return cached.Found ? FromStored(cached.Result) : null;
        }

        var record = await gateways.For(setting.Provider)
            .LookupParticipantAsync(EbillGatewayTarget.From(setting, secrets), criteria, cancellationToken)
            .ConfigureAwait(false);
        if (cached is null)
        {
            cached = new EbillParticipantLookup(criteria.Type, key);
            await lookups.AddAsync(cached, cancellationToken).ConfigureAwait(false);
        }

        cached.Record(record is null ? null : ToStored(record), now, now.AddHours(Math.Max(1, options.Value.LookupCacheHours)));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return record;
    }
}
