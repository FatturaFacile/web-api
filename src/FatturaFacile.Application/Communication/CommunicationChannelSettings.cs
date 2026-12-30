// <copyright file="CommunicationChannelSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>Reads and presents the channel configurations; credentials are stored protected.</summary>
/// <param name="channels">The configurations.</param>
/// <param name="secrets">The secret protector.</param>
public sealed class CommunicationChannelSettings(IRepository<CommunicationChannelSetting> channels, ISecretProtector secrets)
{
    /// <summary>Gets the tracked configuration of a channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration, or null when the company never configured the channel.</returns>
    public async Task<CommunicationChannelSetting?> FindAsync(string channel, CancellationToken cancellationToken)
    {
        var rows = await channels.ListAsync(c => c.Channel == channel, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? null : await channels.GetByIdAsync(rows[0].Id, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Recovers the credentials.</summary>
    /// <param name="setting">The configuration.</param>
    /// <returns>The credentials.</returns>
    public IDictionary<string, string> Credentials(CommunicationChannelSetting? setting)
    {
        var json = setting?.ProtectedCredentials is { } stored ? secrets.Unprotect(stored) : "{}";
        return JsonSerializer.Deserialize<Dictionary<string, string>>(json)!;
    }

    /// <summary>Stores the credentials protected.</summary>
    /// <param name="setting">The configuration.</param>
    /// <param name="credentials">The credentials.</param>
    public void Store(CommunicationChannelSetting setting, IDictionary<string, string> credentials)
    {
        ArgumentNullException.ThrowIfNull(setting);
        ArgumentNullException.ThrowIfNull(credentials);
        setting.ProtectedCredentials = credentials.Count == 0 ? null : secrets.Protect(JsonSerializer.Serialize(credentials));
    }

    /// <summary>Shows a configuration without its secrets.</summary>
    /// <param name="setting">The configuration.</param>
    /// <returns>The representation.</returns>
    public CommunicationChannelDto Present(CommunicationChannelSetting setting)
    {
        ArgumentNullException.ThrowIfNull(setting);
        var credentials = Credentials(setting).AsReadOnly();
        return new CommunicationChannelDto(
            setting.Id,
            setting.Channel,
            setting.Driver,
            setting.IsEnabled,
            credentials.Count > 0,
            credentials.Where(p => !CommunicationCredentials.Secrets.Contains(p.Key, StringComparer.Ordinal)).ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal),
            [.. CommunicationCredentials.Secrets.Where(credentials.ContainsKey)]);
    }
}
