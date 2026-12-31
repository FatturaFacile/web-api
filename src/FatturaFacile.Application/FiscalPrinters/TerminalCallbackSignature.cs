// <copyright file="TerminalCallbackSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// The signature of a terminal callback: the hex HMAC-SHA256, under the webhook secret of the device, of "{timestamp}.{transaction id}." followed
/// by the raw body. The id stops a replay against another payment, the timestamp a replay after the tolerance.
/// </summary>
public static class TerminalCallbackSignature
{
    /// <summary>Computes the signature.</summary>
    /// <param name="secret">The webhook secret.</param>
    /// <param name="timestamp">The unix seconds.</param>
    /// <param name="transactionId">The payment.</param>
    /// <param name="body">The raw body.</param>
    /// <returns>The lower case hex signature.</returns>
    public static string Sign(string secret, string timestamp, Guid transactionId, ReadOnlySpan<byte> body)
    {
        ArgumentNullException.ThrowIfNull(secret);
        var prefix = Encoding.UTF8.GetBytes($"{timestamp}.{transactionId:D}.");
        byte[] signed = [.. prefix, .. body];
        return Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed));
    }

    /// <summary>Whether a call is genuine and recent.</summary>
    /// <param name="secret">The webhook secret.</param>
    /// <param name="command">The call.</param>
    /// <param name="utcNow">The current instant.</param>
    /// <param name="toleranceSeconds">The accepted age.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsGenuine(string secret, ReceiveTerminalCallbackCommand command, DateTime utcNow, int toleranceSeconds)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(command);
        var timestamp = command.Timestamp?.Trim() ?? string.Empty;
        var current = new DateTimeOffset(DateTime.SpecifyKind(utcNow, DateTimeKind.Utc)).ToUnixTimeSeconds();
        if (secret.Length == 0 || !long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds) || Math.Abs(current - seconds) > toleranceSeconds)
        {
            return false;
        }

        var expected = Sign(secret, timestamp, command.Id, command.Body.Span);
        var given = (command.Signature?.Trim() ?? string.Empty).ToUpperInvariant();
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected.ToUpperInvariant()), Encoding.UTF8.GetBytes(given));
    }
}
