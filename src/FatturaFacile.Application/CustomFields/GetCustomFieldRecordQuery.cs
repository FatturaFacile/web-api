// <copyright file="GetCustomFieldRecordQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Reads the custom field values of a record.</summary>
/// <param name="Entity">The entity.</param>
/// <param name="Id">The record.</param>
public sealed record GetCustomFieldRecordQuery(string Entity, Guid Id) : IQuery<CustomFieldRecordDto>;
