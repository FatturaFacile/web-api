// <copyright file="MdmBatchHostedService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.MasterData;
using MediatR;

namespace FatturaFacile.Api.MasterData;

/// <summary>Runs the queued master data batches one at a time.</summary>
/// <param name="queue">The queue.</param>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class MdmBatchHostedService(MdmBatchQueue queue, IServiceScopeFactory scopes, ILogger<MdmBatchHostedService> logger) : BackgroundService
{
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in queue.ReadAllAsync(stoppingToken).ConfigureAwait(false))
        {
            await RunAsync(job, stoppingToken).ConfigureAwait(false);
        }
    }

    [LoggerMessage(EventId = 6401, Level = LogLevel.Information, Message = "Master data batch of tenant {TenantId} queued {Count} duplicate candidates")]
    private static partial void LogDone(ILogger logger, Guid tenantId, int count);

    [LoggerMessage(EventId = 6402, Level = LogLevel.Error, Message = "Master data batch of tenant {TenantId} failed")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid tenantId);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One batch must not stop the service; the failure is logged.")]
    private async Task RunAsync(MdmBatchJob job, CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(job.TenantId);
                scope.ServiceProvider.GetRequiredService<ICompanyBranchProvider>().SetCompanyScope(job.CompanyId, allowedCompanyIds: null);
                var count = await scope.ServiceProvider.GetRequiredService<ISender>()
                    .Send(new RunMdmBatchCommand(job.Enrich, job.ScanDuplicates), cancellationToken)
                    .ConfigureAwait(false);
                LogDone(logger, job.TenantId, count);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, job.TenantId);
        }
    }
}
