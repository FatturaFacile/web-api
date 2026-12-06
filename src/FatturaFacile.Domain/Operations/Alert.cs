// <copyright file="Alert.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Operations;

/// <summary>
/// An operational or fiscal alert of a tenant (table "alerts"): global, or attached to a contact or document. A new
/// alert is active, informational and global.
/// </summary>
/// <param name="title">The title (trimmed, at most <see cref="Alert.TitleMaxLength"/> characters).</param>
public sealed class Alert(string title) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the title.
    /// </summary>
    public const int TitleMaxLength = 255;

    /// <summary>
    /// The maximum length of the message.
    /// </summary>
    public const int MessageMaxLength = 2000;

    /// <summary>
    /// The code of an invalid schedule.
    /// </summary>
    public const string InvalidScheduleCode = "alert_invalid_schedule";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the stored polymorphic type of the target (see <see cref="AlertTargetTypes"/>), or <see langword="null"/>.
    /// </summary>
    public string? AlertableType { get; private set; }

    /// <summary>
    /// Gets the identifier of the target, or <see langword="null"/> for a global alert.
    /// </summary>
    public Guid? AlertableId { get; private set; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; private set; } = NormalizeTitle(title);

    /// <summary>
    /// Gets the message, when any.
    /// </summary>
    public string? Message { get; private set; }

    /// <summary>
    /// Gets the severity code (see <see cref="AlertSeverity"/>).
    /// </summary>
    public string Severity { get; private set; } = AlertSeverity.Info;

    /// <summary>
    /// Gets the start of the validity window (UTC), when limited.
    /// </summary>
    public DateTime? StartsAt { get; private set; }

    /// <summary>
    /// Gets the end of the validity window (UTC), when limited.
    /// </summary>
    public DateTime? EndsAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the alert is enabled.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the title.
    /// </summary>
    /// <param name="title">The title (trimmed, at most <see cref="TitleMaxLength"/> characters).</param>
    public void Retitle(string title) => Title = NormalizeTitle(title);

    /// <summary>
    /// Changes the message; a blank message clears it.
    /// </summary>
    /// <param name="message">The message (at most <see cref="MessageMaxLength"/> characters).</param>
    /// <exception cref="ArgumentOutOfRangeException">The message is too long.</exception>
    public void ChangeMessage(string? message)
    {
        var normalized = string.IsNullOrWhiteSpace(message) ? null : message.Trim();
        if (normalized?.Length > MessageMaxLength)
        {
            throw new ArgumentOutOfRangeException(nameof(message), normalized.Length, $"The message cannot exceed {MessageMaxLength} characters.");
        }

        Message = normalized;
    }

    /// <summary>
    /// Changes the severity.
    /// </summary>
    /// <param name="severity">The severity code.</param>
    /// <exception cref="ArgumentOutOfRangeException">The code is not supported.</exception>
    public void ChangeSeverity(string severity)
    {
        if (!AlertSeverity.IsValid(severity))
        {
            throw new ArgumentOutOfRangeException(nameof(severity), severity, "Unknown alert severity.");
        }

        Severity = severity;
    }

    /// <summary>
    /// Attaches the alert to a target, or makes it global when both values are <see langword="null"/>.
    /// </summary>
    /// <param name="targetAlias">The target alias (see <see cref="AlertTargetTypes"/>), or <see langword="null"/>.</param>
    /// <param name="targetId">The target identifier, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The alias is not supported.</exception>
    public void AttachTo(string? targetAlias, Guid? targetId)
    {
        if (targetAlias is not null && !AlertTargetTypes.IsValid(targetAlias))
        {
            throw new ArgumentOutOfRangeException(nameof(targetAlias), targetAlias, "Unknown alert target type.");
        }

        AlertableType = AlertTargetTypes.ToStoredType(targetAlias);
        AlertableId = targetId;
    }

    /// <summary>
    /// Sets the validity window; the end must follow the start.
    /// </summary>
    /// <param name="startsAt">The start (UTC), or <see langword="null"/>.</param>
    /// <param name="endsAt">The end (UTC), or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The end does not follow the start.</exception>
    public void Schedule(DateTime? startsAt, DateTime? endsAt)
    {
        if (startsAt is not null && endsAt is not null && endsAt <= startsAt)
        {
            throw new BusinessRuleViolationException(InvalidScheduleCode, "The end of an alert must follow its start.");
        }

        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    /// <summary>
    /// Enables or disables the alert.
    /// </summary>
    /// <param name="isActive">The new state.</param>
    public void SetActive(bool isActive) => IsActive = isActive;

    /// <summary>
    /// Determines whether the alert is in force at a given instant.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    /// <returns><see langword="true"/> when active and inside its validity window (bounds included).</returns>
    public bool IsInForce(DateTime now) => IsActive && HasStarted(now) && !HasEnded(now);

    private static string NormalizeTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        var trimmed = title.Trim();
        return trimmed.Length > TitleMaxLength
            ? throw new ArgumentOutOfRangeException(nameof(title), trimmed.Length, $"The title cannot exceed {TitleMaxLength} characters.")
            : trimmed;
    }

    private bool HasStarted(DateTime now) => StartsAt is null || StartsAt <= now;

    private bool HasEnded(DateTime now) => EndsAt is not null && EndsAt < now;
}
