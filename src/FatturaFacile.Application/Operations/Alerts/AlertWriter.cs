// <copyright file="AlertWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Operations;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Applies the supplied fields of a create or update request to an alert.
/// </summary>
/// <param name="targets">The target lookup.</param>
public sealed class AlertWriter(IAlertTargetLookup targets)
{
    /// <summary>
    /// Applies the supplied fields; the target must exist when the request changes it.
    /// </summary>
    /// <param name="alert">The alert.</param>
    /// <param name="fields">The validated fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the fields are applied.</returns>
    public Task ApplyAsync(Alert alert, IAlertFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(alert);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(alert, fields, cancellationToken);
    }

    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task ApplyCoreAsync(Alert alert, IAlertFields fields, CancellationToken cancellationToken)
    {
        if (fields.Title.HasValue)
        {
            alert.Retitle(fields.Title.Value!);
        }

        if (fields.Message.HasValue)
        {
            alert.ChangeMessage(fields.Message.Value);
        }

        if (fields.Severity.HasValue)
        {
            alert.ChangeSeverity(fields.Severity.Value!);
        }

        if (fields.AlertableType.HasValue || fields.AlertableId.HasValue)
        {
            var alias = fields.AlertableType.HasValue ? Blank(fields.AlertableType.Value) : AlertTargetTypes.ToAlias(alert.AlertableType);
            var id = fields.AlertableId.Or(alert.AlertableId);
            if (alias is not null && id is { } targetId && !await targets.ExistsAsync(alias, targetId, cancellationToken).ConfigureAwait(false))
            {
                throw EntityNotFoundException.For(AlertTargetTypes.ToStoredType(alias)!, targetId);
            }

            alert.AttachTo(alias, id);
        }

        if (fields.StartsAt.HasValue || fields.EndsAt.HasValue)
        {
            alert.Schedule(fields.StartsAt.Or(alert.StartsAt), fields.EndsAt.Or(alert.EndsAt));
        }

        if (fields.IsActive.Value is { } isActive)
        {
            alert.SetActive(isActive);
        }
    }
}
