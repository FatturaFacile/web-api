// <copyright file="OmniFallbackRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.OmnichannelMessaging;
using MediatR;

namespace FatturaFacile.Api.OmnichannelMessaging;

/// <summary>Sends the SMS fallback of the messages that stayed undelivered, each inside its company.</summary>
/// <param name="scopes">The service scopes.</param>
/// <param name="logger">The log.</param>
public sealed partial class OmniFallbackRunner(IServiceScopeFactory scopes, ILogger<OmniFallbackRunner> logger)
{
    /// <summary>Handles every due message once.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of SMS sent.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One message must not stop the others; the failure is logged.")]
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<OmniFallbackCandidate> due;
        var listing = scopes.CreateAsyncScope();
        await using (listing.ConfigureAwait(false))
        {
            due = await listing.ServiceProvider.GetRequiredService<ISender>().Send(new ListDueOmniFallbacksQuery(), cancellationToken).ConfigureAwait(false);
        }

        var sent = 0;
        foreach (var candidate in due)
        {
            try
            {
                var scope = scopes.CreateAsyncScope();
                await using (scope.ConfigureAwait(false))
                {
                    scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(candidate.TenantId);
                    var command = new EvaluateOmniFallbackCommand(candidate.MessageId);
                    sent += await scope.ServiceProvider.GetRequiredService<ISender>().Send(command, cancellationToken).ConfigureAwait(false) ? 1 : 0;
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogFailed(logger, exception, candidate.MessageId);
            }
        }

        return sent;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "SMS fallback of message {MessageId} failed")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid messageId);
}
