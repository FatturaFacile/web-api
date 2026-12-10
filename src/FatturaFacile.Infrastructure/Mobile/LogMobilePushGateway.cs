// <copyright file="LogMobilePushGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Mobile.Common;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Mobile;

/// <summary>
/// The default <see cref="IMobilePushGateway"/> (Laravel "LogPushGateway"): it records the push in the log, with a hash of the token,
/// and delivers nothing. Register a relay in front of FCM and APNs to deliver for real.
/// </summary>
/// <param name="logger">The logger.</param>
public sealed partial class LogMobilePushGateway(ILogger<LogMobilePushGateway> logger) : IMobilePushGateway
{
    /// <inheritdoc/>
    public Task<bool> SendAsync(string provider, string token, MobilePushMessage message, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        ArgumentNullException.ThrowIfNull(message);
        var tokenHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)))[..12];
        LogPush(logger, provider, tokenHash, message.Title, message.Category, message.Silent);
        return Task.FromResult(true);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "mobile.push provider={Provider} token_hash={TokenHash} title={Title} category={Category} silent={Silent}")]
    private static partial void LogPush(ILogger logger, string provider, string tokenHash, string title, string? category, bool silent);
}
