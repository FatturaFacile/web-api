// <copyright file="SavePreservationSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="SavePreservationSettingsCommand"/>: owners and administrators set the years each class is kept, record the
/// confirmation of the accountant and point the archive to a time stamp authority; the credentials are stored protected.
/// </summary>
/// <param name="store">The settings store.</param>
/// <param name="access">Who may do what.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SavePreservationSettingsCommandHandler(
    PreservationSettingsStore store,
    TrustAccess access,
    ISecretProtector secrets,
    TrustAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SavePreservationSettingsCommand, PreservationSettingsDto>
{
    /// <inheritdoc/>
    public Task<PreservationSettingsDto> Handle(SavePreservationSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Describe(PreservationSettingsDto view) => new(StringComparer.Ordinal)
    {
        ["retention_years"] = view.ConfiguredYears,
        ["confirmed_by_accountant"] = view.ConfirmedByAccountant,
        ["timestamp_url"] = view.Timestamp.TsaUrl,
        ["timestamp_provider"] = view.Timestamp.TsaProviderName,
        ["timestamp_qualified"] = view.Timestamp.TsaDeclaredQualified,
        ["timestamp_credentials"] = view.Timestamp.HasUsername || view.Timestamp.HasPassword,
    };

    private static string? Trimmed(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<PreservationSettingsDto> HandleCoreAsync(SavePreservationSettingsCommand request, CancellationToken cancellationToken)
    {
        var userId = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var before = PreservationSettingsPresenter.Present(setting);
        ApplyRetention(request, setting, userId);
        if (request.Notes.HasValue)
        {
            setting.Notes = string.IsNullOrWhiteSpace(request.Notes.Value) ? null : request.Notes.Value.Trim();
        }

        if (request.Timestamp.HasValue && request.Timestamp.Value is { } timestamp)
        {
            ApplyTimestamp(timestamp, setting);
        }

        var after = PreservationSettingsPresenter.Present(setting);
        await audit.AppendSettingsAsync(setting, Describe(before), Describe(after), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return after;
    }

    private void ApplyRetention(SavePreservationSettingsCommand request, PreservationSetting setting, Guid userId)
    {
        if (request.RetentionYears.HasValue)
        {
            var years = (request.RetentionYears.Value ?? new Dictionary<string, int?>(StringComparer.Ordinal))
                .Where(p => p.Value.HasValue)
                .ToDictionary(p => p.Key, p => p.Value!.Value, StringComparer.Ordinal);
            setting.RetentionYearsJson = PreservationSettingsStore.WriteYears(years);
        }

        if (request.ConfirmedByAccountant.HasValue)
        {
            if (request.ConfirmedByAccountant.Value == true)
            {
                setting.RetentionConfirmedAt ??= clock.UtcNow;
                setting.RetentionConfirmedBy ??= userId;
            }
            else
            {
                setting.RetentionConfirmedAt = null;
                setting.RetentionConfirmedBy = null;
            }
        }
    }

    private void ApplyTimestamp(PreservationTimestampInput input, PreservationSetting setting)
    {
        if (input.TsaUrl.HasValue)
        {
            setting.TsaUrl = Trimmed(input.TsaUrl.Value);
        }

        if (input.TsaUsername.HasValue)
        {
            setting.TsaUsername = Protect(input.TsaUsername.Value);
        }

        if (input.TsaPassword.HasValue)
        {
            setting.TsaPassword = Protect(input.TsaPassword.Value);
        }

        if (input.TsaProviderName.HasValue)
        {
            setting.TsaProviderName = Trimmed(input.TsaProviderName.Value);
        }

        if (input.TsaDeclaredQualified.HasValue)
        {
            setting.TsaDeclaredQualified = input.TsaDeclaredQualified.Value == true;
        }
    }

    private string? Protect(string? value) => string.IsNullOrEmpty(value) ? null : secrets.Protect(value);
}
