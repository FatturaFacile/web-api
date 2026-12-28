// <copyright file="UpdateCustomFieldDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Changes a custom field.</summary>
/// <param name="Id">The definition.</param>
/// <param name="Input">The fields.</param>
public sealed record UpdateCustomFieldDefinitionCommand(Guid Id, CustomFieldDefinitionInput Input) : IRequest<CustomFieldDefinitionDto>, ITransactionalRequest;
