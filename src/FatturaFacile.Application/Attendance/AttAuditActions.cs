// <copyright file="AttAuditActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// The actions of the attendance audit log and how they map to the entries of the working time history of human resources, which is the
/// only log: a punch or a daily entry that was created, changed or voided, and a correction request that was approved or rejected.
/// </summary>
public static class AttAuditActions
{
    /// <summary>A punch or a daily entry was recorded.</summary>
    public const string Created = "created";

    /// <summary>A record was changed, replaced by a correction or voided.</summary>
    public const string Rectified = "rectified";

    /// <summary>A correction request was approved.</summary>
    public const string Approved = "approved";

    /// <summary>A correction request was rejected.</summary>
    public const string Rejected = "rejected";

    private const string ApprovedRecord = "Approved";
    private const string RejectedRecord = "Rejected";

    /// <summary>Gets the actions.</summary>
    public static IReadOnlyList<string> All { get; } = [Created, Rectified, Approved, Rejected];

    /// <summary>Gets the kinds of record the attendance log is about.</summary>
    public static IReadOnlyList<string> EntityTypes { get; } = ["TimeClockEvent", "TimeDailyRecord", "AttCorrection"];

    /// <summary>Maps the action of a history entry to the action of the attendance log.</summary>
    /// <param name="record">The action of the history entry.</param>
    /// <returns>The action.</returns>
    public static string FromRecord(string record) => record switch
    {
        TimeAuditRecord.Created => Created,
        ApprovedRecord => Approved,
        RejectedRecord => Rejected,
        _ => Rectified,
    };

    /// <summary>Maps an action of the attendance log to the actions of the history entries.</summary>
    /// <param name="action">The action of the log.</param>
    /// <returns>The actions of the history.</returns>
    public static IReadOnlyList<string> ToRecords(string action) => action switch
    {
        Created => [TimeAuditRecord.Created],
        Approved => [ApprovedRecord],
        Rejected => [RejectedRecord],
        _ => [TimeAuditRecord.Modified, TimeAuditRecord.Amended, TimeAuditRecord.Deleted],
    };
}
