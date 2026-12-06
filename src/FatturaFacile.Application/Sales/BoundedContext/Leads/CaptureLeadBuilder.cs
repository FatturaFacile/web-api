// <copyright file="CaptureLeadBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Leads;

/// <summary>
/// Builds an omnichannel lead (Laravel "CaptureAndScoreLeadHandler"): de-duplicates it by the hash of the e-mail address, the
/// fiscal identifier or the name, scores it, routes it to a territory and sets its lifecycle stage.
/// </summary>
/// <param name="leads">The lead repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class CaptureLeadBuilder(IRepository<SbcOmnichannelLead> leads, ITenantProvider tenants)
    : ISbcRecordBuilder<CaptureLeadCommand, SbcOmnichannelLead>
{
    private const string ItalyCode = "IT";
    private const string DefaultChannel = "web_form";
    private const int MaxScore = 100;
    private const int SqlThreshold = 75;
    private const int MqlThreshold = 50;

    /// <inheritdoc/>
    public Task<SbcOmnichannelLead> BuildAsync(CaptureLeadCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return BuildCoreAsync(command, cancellationToken);
    }

    private static int BehavioralScore(string channel) => channel switch
    {
        "quote_request" or "erp_trial" => 40,
        "webinar" or "trade_fair" => 30,
        _ => 20,
    };

    private static string StageOf(int totalScore) => totalScore switch
    {
        >= SqlThreshold => LeadLifecycleStages.Sql,
        >= MqlThreshold => LeadLifecycleStages.Mql,
        _ => LeadLifecycleStages.Captured,
    };

    private static string SourceKey(string email, string fiscal, string fullName)
    {
        var fallback = fiscal.Length > 0 ? fiscal : fullName.Trim().ToLowerInvariant();
        return email.Length > 0 ? email : fallback;
    }

    private async Task<SbcOmnichannelLead> BuildCoreAsync(CaptureLeadCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Value?.Trim().ToLowerInvariant() ?? string.Empty;
        var fiscal = command.FiscalIdentifier.Value?.Trim().ToUpperInvariant() ?? string.Empty;
        var source = SourceKey(email, fiscal, command.FullName.Value!);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(tenants.TenantId?.ToString("D", CultureInfo.InvariantCulture) + "|" + source))).ToLowerInvariant();
        var channel = command.SourceChannel.Value ?? DefaultChannel;
        var demographic = command.DemographicScore.Value ?? (email.Length > 0 ? 25 : 10);
        var behavioral = command.BehavioralScore.Value ?? BehavioralScore(channel);
        var firmographic = command.FirmographicScore.Value ?? (fiscal.Length > 0 ? 30 : 15);
        var total = Math.Min(MaxScore, demographic + behavioral + firmographic);
        var country = command.Country.Value?.ToUpperInvariant() ?? "CH";
        var italian = string.Equals(country, ItalyCode, StringComparison.Ordinal);
        var existing = (await leads.ListAsync(l => l.DedupHash == hash, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return new SbcOmnichannelLead
        {
            DuplicateOfId = existing?.Id,
            LeadCode = command.LeadCode.Value ?? SbcCodes.Next("LEAD-", 6),
            SourceChannel = channel,
            FullName = command.FullName.Value!,
            CompanyName = command.CompanyName.Value,
            Email = email.Length > 0 ? email : null,
            Phone = command.Phone.Value,
            Country = country,
            FiscalIdentifier = fiscal.Length > 0 ? fiscal : null,
            DedupHash = hash,
            IsDuplicate = existing is not null,
            DemographicScore = demographic,
            BehavioralScore = behavioral,
            FirmographicScore = firmographic,
            TotalScore = total,
            LifecycleStage = command.LifecycleStage.Value ?? StageOf(total),
            AssignedRepName = command.AssignedRepName.Value ?? (italian ? "Giulia Conti" : "Lukas Meier"),
            AssignedTerritory = command.AssignedTerritory.Value ?? (italian ? "IT-NORTH-MILAN" : "CH-TI-ZURICH"),
            RoutingRuleApplied = "AUTO_TERRITORY_" + country,
            UtmMetadata = SbcJson.Raw(command.UtmMetadata.Value) ?? "[]",
        };
    }
}
