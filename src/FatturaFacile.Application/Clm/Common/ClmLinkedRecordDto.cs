// <copyright file="ClmLinkedRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// A record of another module linked to a contract (Laravel "ClmLinkedRecordResource"). The amounts are decimal strings with
/// four decimals.
/// </summary>
/// <param name="Id">The link.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="ModuleCode">The module.</param>
/// <param name="LinkedEntityType">The kind of the linked record.</param>
/// <param name="LinkedEntityId">The linked record.</param>
/// <param name="ExternalReference">The number or code of the linked record.</param>
/// <param name="CommittedAmount">The committed amount.</param>
/// <param name="ConsumedAmount">The consumed amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="SyncIndexation">Whether the contract indexation is passed on.</param>
/// <param name="LastSyncedAt">When the amounts were last read.</param>
public sealed record ClmLinkedRecordDto(
    Guid Id,
    Guid ContractId,
    string ModuleCode,
    string LinkedEntityType,
    Guid LinkedEntityId,
    string? ExternalReference,
    string CommittedAmount,
    string ConsumedAmount,
    string Currency,
    bool SyncIndexation,
    DateTime? LastSyncedAt);
