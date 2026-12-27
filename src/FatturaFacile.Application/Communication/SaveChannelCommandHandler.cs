// <copyright file="SaveChannelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="SaveChannelCommand"/>.</summary>
/// <param name="channels">The configurations.</param>
/// <param name="settings">The configuration rules.</param>
/// <param name="hosts">The public host check.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveChannelCommandHandler(
    IRepository<CommunicationChannelSetting> channels,
    CommunicationChannelSettings settings,
    IPublicHostChecker hosts,
    IAuditLedger ledger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveChannelCommand, CommunicationChannelDto>
{
    private const string Module = "MODULE_23_COMMUNICATION";

    /// <inheritdoc/>
    public Task<CommunicationChannelDto> Handle(SaveChannelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Snapshot(CommunicationChannelSetting setting, IEnumerable<string> keys) => new(StringComparer.Ordinal)
    {
        ["driver"] = setting.Driver,
        ["is_enabled"] = setting.IsEnabled,
        ["credential_keys"] = keys.Order(StringComparer.Ordinal).ToArray(),
    };

    private async Task<CommunicationChannelDto> HandleCoreAsync(SaveChannelCommand request, CancellationToken cancellationToken)
    {
        if (!CommunicationChannelCodes.All.Contains(request.Channel, StringComparer.Ordinal))
        {
            throw CommunicationErrors.UnknownChannel();
        }

        var existing = await settings.FindAsync(request.Channel, cancellationToken).ConfigureAwait(false);
        var setting = existing ?? new CommunicationChannelSetting { Channel = request.Channel };
        var stored = settings.Credentials(existing);
        var before = existing is null ? null : Snapshot(existing, stored.Keys);

        var driver = request.Input.Driver!;
        var allowed = CommunicationCredentials.For(driver);
        var credentials = stored.Where(p => allowed.Contains(p.Key, StringComparer.Ordinal)).ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
        var sent = request.Input.Credentials ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var (key, element) in sent)
        {
            var value = element.ValueKind == JsonValueKind.Null ? string.Empty : element.ToString();
            if (value.Length == 0)
            {
                _ = credentials.Remove(key);
            }
            else
            {
                credentials[key] = value;
            }
        }

        setting.Driver = driver;
        setting.IsEnabled = request.Input.IsEnabled ?? true;
        if (string.Equals(driver, CommunicationDrivers.Smtp, StringComparison.Ordinal) && setting.IsEnabled)
        {
            await CheckServerAsync(credentials, cancellationToken).ConfigureAwait(false);
        }

        settings.Store(setting, credentials);
        if (existing is null)
        {
            await channels.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            channels.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var after = Snapshot(setting, credentials.Keys);
        after["credential_keys_changed"] = sent.Keys.Order(StringComparer.Ordinal).ToArray();
        var action = existing is null ? "COMMUNICATION_CHANNEL_CONFIGURED" : "COMMUNICATION_CHANNEL_UPDATED";
        await ledger.AppendAsync(new AppendAuditEntry(Module, action, "CommunicationChannel", setting.Id.ToString("D"), before, after), cancellationToken).ConfigureAwait(false);
        return settings.Present(setting);
    }

    private async Task CheckServerAsync(IDictionary<string, string> credentials, CancellationToken cancellationToken)
    {
        if (!credentials.TryGetValue(CommunicationCredentials.Host, out var host))
        {
            throw CommunicationErrors.HostRequired();
        }

        if (!credentials.ContainsKey(CommunicationCredentials.FromAddress))
        {
            throw CommunicationErrors.SenderRequired();
        }

        if (!await hosts.IsAllowedAsync(host, cancellationToken).ConfigureAwait(false))
        {
            throw CommunicationErrors.NonPublicHost();
        }
    }
}
