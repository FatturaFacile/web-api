// <copyright file="RequestRateSyncCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using MediatR;

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>
/// Handles <see cref="RequestRateSyncCommand"/> (Laravel "RequestExchangeRateSyncHandler"): opens a run per provider and reads its feed.
/// A provider already queued or running, for longer than <see cref="StaleAfterMinutes"/> minutes at most, refuses the request.
/// </summary>
/// <param name="runs">The runs.</param>
/// <param name="runner">The feed reader.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestRateSyncCommandHandler(
    IRepository<ExchangeRateSyncRun> runs,
    RateSyncRunner runner,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RequestRateSyncCommand, RateSyncResultDto>
{
    /// <summary>The minutes after which a queued or running run is considered lost.</summary>
    public const int StaleAfterMinutes = 30;

    /// <inheritdoc/>
    public Task<RateSyncResultDto> Handle(RequestRateSyncCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IReadOnlyList<string> ProvidersOf(RequestRateSyncCommand request)
    {
        return request.Providers is { Count: > 0 } named
            ? [.. named.Distinct(StringComparer.Ordinal)]
            : ExchangeRateProviders.Default;
    }

    private async Task<RateSyncResultDto> HandleCoreAsync(RequestRateSyncCommand request, CancellationToken cancellationToken)
    {
        var providers = ProvidersOf(request);
        var cutoff = clock.UtcNow.AddMinutes(-StaleAfterMinutes);
        var active = await runs.ListAsync(r => (r.Status == ExchangeRateSyncStatuses.Queued || r.Status == ExchangeRateSyncStatuses.Running) && r.CreatedAt > cutoff, cancellationToken).ConfigureAwait(false);
        foreach (var provider in providers)
        {
            if (active.Any(r => string.Equals(r.Provider, provider, StringComparison.Ordinal)))
            {
                throw RateSyncErrors.AlreadyRunning(provider);
            }
        }

        var opened = new List<ExchangeRateSyncRun>();
        foreach (var provider in providers)
        {
            var run = new ExchangeRateSyncRun { Provider = provider, Trigger = ExchangeRateSyncTriggers.Manual, RequestedBy = currentUser.UserId };
            await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
            await runner.RunAsync(run, cancellationToken).ConfigureAwait(false);
            opened.Add(run);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RateSyncResultDto([.. opened.Select(ExchangeRateSyncRunDto.From)]);
    }
}
