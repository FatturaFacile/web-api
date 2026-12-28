// <copyright file="RestoreCustomFieldDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Restores an archived custom field.</summary>
/// <param name="Id">The definition.</param>
public sealed record RestoreCustomFieldDefinitionCommand(Guid Id) : IRequest<CustomFieldDefinitionDto>, ITransactionalRequest;
