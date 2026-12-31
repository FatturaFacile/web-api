// <copyright file="CreateCustomFieldDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Creates a custom field.</summary>
/// <param name="Input">The fields.</param>
public sealed record CreateCustomFieldDefinitionCommand(CustomFieldDefinitionInput Input) : IRequest<CustomFieldDefinitionDto>, ITransactionalRequest;
