// <copyright file="SaveCustomFieldRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Sets custom field values of a record; only the fields sent change.</summary>
/// <param name="Entity">The entity.</param>
/// <param name="Id">The record.</param>
/// <param name="CustomFields">The values by key; an empty value clears a field.</param>
public sealed record SaveCustomFieldRecordCommand(string Entity, Guid Id, IReadOnlyDictionary<string, JsonElement>? CustomFields)
    : ICommand<CustomFieldRecordDto>;
