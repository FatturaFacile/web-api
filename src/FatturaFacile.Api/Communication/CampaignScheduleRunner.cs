// <copyright file="CampaignScheduleRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Api.Communication;

/// <summary>
/// Sends the scheduled campaigns that are due, each inside its company. A campaign that can never be sent (its segment is
/// missing or not supported) is marked failed, so that it is reported once.
/// </summary>
/// <param name="scopes">The service scopes.</param>
/// <param name="logger">The log.</param>
public sealed partial class CampaignScheduleRunner(IServiceScopeFactory scopes, ILogger<CampaignScheduleRunner> logger)
{
    /// <summary>Handles every due campaign once.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of campaigns sent.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One campaign must not stop the others; the failure is logged.")]
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<DueCampaign> due;
        var listing = scopes.CreateAsyncScope();
        await using (listing.ConfigureAwait(false))
        {
            due = await listing.ServiceProvider.GetRequiredService<ISender>().Send(new ListDueCampaignsQuery(), cancellationToken).ConfigureAwait(false);
        }

        var sent = 0;
        foreach (var campaign in due)
        {
            try
            {
                var scope = scopes.CreateAsyncScope();
                await using (scope.ConfigureAwait(false))
                {
                    scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(campaign.TenantId);
                    var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                    try
                    {
                        _ = await sender.Send(new SendCampaignCommand(campaign.CampaignId), cancellationToken).ConfigureAwait(false);
                        sent++;
                    }
                    catch (FieldRuleViolationException exception)
                    {
                        LogFailed(logger, exception, campaign.CampaignId);
                        _ = await sender.Send(new FailCampaignCommand(campaign.CampaignId), cancellationToken).ConfigureAwait(false);
                    }
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogFailed(logger, exception, campaign.CampaignId);
            }
        }

        return sent;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Scheduled campaign {CampaignId} failed")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid campaignId);
}
