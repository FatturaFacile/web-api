// <copyright file="SendDailySummaryTestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Handles <see cref="SendDailySummaryTestCommand"/> (Laravel "RateLimiter" of five attempts per five minutes, counted over
/// the test deliveries of the user).
/// </summary>
/// <param name="access">The report access.</param>
/// <param name="directory">The account directory.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="queue">The report queue.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendDailySummaryTestCommandHandler(
    ReportAccess access,
    IMfaDirectory directory,
    IRepository<ScheduledReportDelivery> deliveries,
    ReportQueue queue,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SendDailySummaryTestCommand, ReportQueuedDto>
{
    private const int MaxAttempts = 5;
    private const int WindowSeconds = 300;

    /// <inheritdoc/>
    public Task<ReportQueuedDto> Handle(SendDailySummaryTestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ReportQueuedDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var userId = access.RequireUser();
        var now = clock.UtcNow;
        var since = now.AddSeconds(-WindowSeconds);
        var recent = await deliveries.ListAsync(d => d.TenantId == tenantId && d.UserId == userId && d.IsTest && d.QueuedAt > since, cancellationToken).ConfigureAwait(false);
        if (recent.Count >= MaxAttempts)
        {
            var oldest = recent.Min(d => d.QueuedAt);
            throw ReportErrors.TestRateLimited(Math.Max(1, (int)Math.Ceiling(WindowSeconds - (now - oldest).TotalSeconds)));
        }

        var account = (await directory.ListAsync([userId], cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? throw ReportErrors.TargetUserNotMember();
        await queue.QueueAsync(tenantId, userId, account.Email, isTest: true, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ReportQueuedDto(Queued: true, account.Email, IsTest: true);
    }
}
