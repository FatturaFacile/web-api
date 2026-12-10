// <copyright file="ClmLinkedRecordSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// What a linked record of another module holds, read when it is linked to a contract.
/// </summary>
/// <param name="EntityType">The kind of the record.</param>
/// <param name="Reference">The number or code of the record.</param>
/// <param name="CommittedAmount">The committed amount.</param>
/// <param name="ConsumedAmount">The consumed amount.</param>
/// <param name="Currency">The currency.</param>
public sealed record ClmLinkedRecordSnapshot(string EntityType, string? Reference, decimal CommittedAmount, decimal ConsumedAmount, string Currency);
