// <copyright file="ScimDeleteGroupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Deprovisions a group: the mapping is removed, the roles already granted to the members are kept.
/// </summary>
/// <param name="Id">The group (mapping) identifier.</param>
public sealed record ScimDeleteGroupCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
