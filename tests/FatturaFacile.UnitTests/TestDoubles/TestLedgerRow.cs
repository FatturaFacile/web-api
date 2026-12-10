// <copyright file="TestLedgerRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AuditLedger;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A row of the audit ledger whose every field can be changed with a "with" expression, to build chains and tamper with them.
/// </summary>
public sealed record TestLedgerRow : IAuditLedgerRow
{
    public Guid EntryId { get; init; } = Guid.CreateVersion7();

    public Guid? TenantId { get; init; }

    public Guid CompanyId { get; init; }

    public DateTime EventTimestamp { get; init; }

    public string ModuleCode { get; init; } = "INVOICING";

    public string Action { get; init; } = "CREATED";

    public string ResourceType { get; init; } = "Invoice";

    public string ResourceId { get; init; } = "inv-1";

    public Guid? ActorUserId { get; init; }

    public string ActorType { get; init; } = "user";

    public string? ActorRef { get; init; }

    public string? ImpersonatorRef { get; init; }

    public string? Channel { get; init; } = "web";

    public string? RequestId { get; init; }

    public string? Category { get; init; } = "crud";

    public string? ChangesJson { get; init; }

    public string? ContextJson { get; init; }

    public string? IpAddress { get; init; }

    public string? UserAgent { get; init; }

    public long Sequence { get; init; }

    public int KeyVersion { get; init; } = 1;

    public int HashVersion { get; init; } = 2;

    public string PreviousHash { get; init; } = string.Empty;

    public string RecordHash { get; init; } = string.Empty;
}
