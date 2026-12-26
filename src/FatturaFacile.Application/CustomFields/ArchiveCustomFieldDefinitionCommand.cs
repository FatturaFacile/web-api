// <copyright file="ArchiveCustomFieldDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Archives a custom field; its values are kept.</summary>
/// <param name="Id">The definition.</param>
public sealed record ArchiveCustomFieldDefinitionCommand(Guid Id) : IRequest<bool>, ITransactionalRequest;
