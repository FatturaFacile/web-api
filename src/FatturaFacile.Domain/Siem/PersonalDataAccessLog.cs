// <copyright file="PersonalDataAccessLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Siem;

/// <summary>One record of the personal data access journal, CH nLPD / OFDo art. 4 (table "personal_data_access_audit_logs").</summary>
public sealed class PersonalDataAccessLog : ChainedRecord
{
    /// <summary>Gets or sets who acted.</summary>
    public Guid? ActorUserId { get; set; }

    /// <summary>Gets or sets the kind of the subject entity.</summary>
    public string SubjectEntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject, when the request names one.</summary>
    public string? SubjectEntityId { get; set; }

    /// <summary>Gets or sets the operation, one of <see cref="DataAccessActions"/>.</summary>
    public string Action { get; set; } = DataAccessActions.Read;

    /// <summary>Gets or sets the W3C trace identifier.</summary>
    public string? TraceId { get; set; }

    /// <summary>Gets or sets the client address.</summary>
    public string? IpAddress { get; set; }

    /// <inheritdoc/>
    public override void AddPayload(IDictionary<string, object?> payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        payload["actor_user_id"] = ActorUserId;
        payload["subject_entity_type"] = SubjectEntityType;
        payload["subject_entity_id"] = SubjectEntityId;
        payload["action"] = Action;
        payload["trace_id"] = TraceId;
        payload["ip_address"] = IpAddress;
    }
}
