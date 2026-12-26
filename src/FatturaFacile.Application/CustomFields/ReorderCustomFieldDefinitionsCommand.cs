// <copyright file="ReorderCustomFieldDefinitionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Reorders the fields of an entity and moves them between tabs and sections.</summary>
/// <param name="EntityType">The entity.</param>
/// <param name="Items">The new places.</param>
public sealed record ReorderCustomFieldDefinitionsCommand(string? EntityType, IReadOnlyList<CustomFieldOrderItem> Items) : IRequest<bool>, ITransactionalRequest;
