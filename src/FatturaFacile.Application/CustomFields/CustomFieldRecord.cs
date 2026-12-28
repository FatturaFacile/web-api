// <copyright file="CustomFieldRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>A record of an entity as the custom fields see it.</summary>
/// <param name="Id">The record.</param>
/// <param name="IsGlobal">Whether it is a shared record no company may change.</param>
/// <param name="IsLocked">Whether its state forbids changes.</param>
/// <param name="Standard">The standard fields by name.</param>
public sealed record CustomFieldRecord(Guid Id, bool IsGlobal, bool IsLocked, IReadOnlyDictionary<string, object?> Standard);
