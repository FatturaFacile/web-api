// <copyright file="DeleteScimGroupMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Removes a SCIM group mapping. The roles already granted to the members are kept.
/// </summary>
/// <param name="Id">The mapping identifier.</param>
public sealed record DeleteScimGroupMappingCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
