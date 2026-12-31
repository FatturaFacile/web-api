// <copyright file="OmniAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The rules of the channel accounts.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="secrets">The secret protector.</param>
public sealed class OmniAccounts(IRepository<OmniMessagingAccount> accounts, ISecretProtector secrets)
{
    private const int SecretLength = 40;
    private const string SecretAlphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private static readonly string[] DefaultKeywords = ["STOP", "STOPP", "ARRET", "UNSUBSCRIBE"];

    /// <summary>The keywords in force.</summary>
    /// <param name="stored">The stored keywords.</param>
    /// <returns>The stored ones, or the defaults.</returns>
    public static IReadOnlyList<string> EffectiveKeywords(IReadOnlyList<string>? stored) => stored is { Count: > 0 } ? stored : DefaultKeywords;

    /// <summary>Generates a callback secret.</summary>
    /// <returns>The secret in clear.</returns>
    public static string NewWebhookSecret() => RandomNumberGenerator.GetString(SecretAlphabet, SecretLength);

    /// <summary>Gives an account without a callback secret a random one.</summary>
    /// <param name="account">The account.</param>
    public void EnsureWebhookSecret(OmniMessagingAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        account.ProtectedWebhookSecret ??= secrets.Protect(NewWebhookSecret());
    }

    /// <summary>Gets a tracked account.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    /// <exception cref="EntityNotFoundException">The tenant has no such account.</exception>
    public async Task<OmniMessagingAccount> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } ? row : throw OmniErrors.AccountNotFound();
    }

    /// <summary>Recovers the credentials of an account.</summary>
    /// <param name="account">The account.</param>
    /// <returns>The credentials.</returns>
    public IReadOnlyDictionary<string, string> Credentials(OmniMessagingAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        Dictionary<string, string> none = [with(StringComparer.Ordinal)];
        return account.ProtectedCredentials is { } stored
            ? JsonSerializer.Deserialize<Dictionary<string, string>>(secrets.Unprotect(stored))!
            : none;
    }

    /// <summary>Recovers the callback secret.</summary>
    /// <param name="account">The account.</param>
    /// <returns>The secret, or null.</returns>
    public string? WebhookSecret(OmniMessagingAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        return account.ProtectedWebhookSecret is { } stored ? secrets.Unprotect(stored) : null;
    }

    /// <summary>Applies the sent members to an account.</summary>
    /// <param name="account">The account.</param>
    /// <param name="input">The members.</param>
    public void Apply(OmniMessagingAccount account, OmniAccountInput input)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(input);
        ApplyProfile(account, input);
        account.FallbackDelayMinutes = input.FallbackDelayMinutes ?? account.FallbackDelayMinutes;
        account.IsActive = input.IsActive ?? account.IsActive;
        account.IsDefaultForChannel = input.IsDefaultForChannel ?? account.IsDefaultForChannel;
        ApplySecrets(account, input);
    }

    /// <summary>Leaves one default account per channel family.</summary>
    /// <param name="account">The account just saved as default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SettleDefaultAsync(OmniMessagingAccount account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        return SettleDefaultCoreAsync(account, cancellationToken);
    }

    private static void ApplyProfile(OmniMessagingAccount account, OmniAccountInput input)
    {
        account.DisplayName = input.DisplayName ?? account.DisplayName;
        if (input.Has(nameof(input.WabaPhoneNumberId)))
        {
            account.WabaPhoneNumberId = input.WabaPhoneNumberId;
        }

        if (input.Has(nameof(input.WabaBusinessAccountId)))
        {
            account.WabaBusinessAccountId = input.WabaBusinessAccountId;
        }

        if (input.Has(nameof(input.TelegramBotUsername)))
        {
            account.TelegramBotUsername = input.TelegramBotUsername;
        }

        if (input.Has(nameof(input.AlphanumericSenderId)))
        {
            account.AlphanumericSenderId = input.AlphanumericSenderId;
        }

        if (input.Has(nameof(input.AgcomAliasRegistrationCode)))
        {
            account.AgcomAliasRegistrationCode = input.AgcomAliasRegistrationCode;
        }

        if (input.Has(nameof(input.OptOutKeywords)))
        {
            account.OptOutKeywords = input.OptOutKeywords?
                .Where(w => !string.IsNullOrWhiteSpace(w))
                .Select(w => w!.Trim().ToUpperInvariant())
                .Distinct(StringComparer.Ordinal)
                .ToList();
        }
    }

    private async Task SettleDefaultCoreAsync(OmniMessagingAccount account, CancellationToken cancellationToken)
    {
        if (!account.IsDefaultForChannel)
        {
            return;
        }

        var family = OmniChannelTypes.Family(account.ChannelType);
        var types = OmniChannelTypes.All.Where(t => string.Equals(OmniChannelTypes.Family(t), family, StringComparison.Ordinal)).ToArray();
        var others = await accounts.ListAsync(a => a.Id != account.Id && a.IsDefaultForChannel && types.Contains(a.ChannelType), cancellationToken).ConfigureAwait(false);
        foreach (var id in others.Select(o => o.Id))
        {
            if (await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } row)
            {
                row.IsDefaultForChannel = false;
                accounts.Update(row);
            }
        }
    }

    private void ApplySecrets(OmniMessagingAccount account, OmniAccountInput input)
    {
        var sent = (input.Credentials ?? new Dictionary<string, string?>(StringComparer.Ordinal))
            .Where(p => OmniCredentialKeys.All.Contains(p.Key, StringComparer.Ordinal))
            .Append(new KeyValuePair<string, string?>(OmniCredentialKeys.VerifyToken, input.VerifyToken))
            .Where(p => !string.IsNullOrWhiteSpace(p.Value))
            .ToList();
        if (sent.Count > 0)
        {
            var merged = new Dictionary<string, string>(Credentials(account), StringComparer.Ordinal);
            foreach (var (key, value) in sent)
            {
                merged[key] = value!.Trim();
            }

            account.ProtectedCredentials = secrets.Protect(JsonSerializer.Serialize(merged));
        }

        if (!string.IsNullOrWhiteSpace(input.WebhookSecret))
        {
            account.ProtectedWebhookSecret = secrets.Protect(input.WebhookSecret.Trim());
        }
    }
}
