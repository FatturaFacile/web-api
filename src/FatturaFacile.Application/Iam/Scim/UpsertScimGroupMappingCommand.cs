// <copyright file="UpsertScimGroupMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Creates or updates the mapping of an identity provider group (matched ignoring case) to a tenant role.
/// </summary>
/// <param name="GroupName">The group name in the identity provider.</param>
/// <param name="Role">The provisionable tenant role.</param>
public sealed record UpsertScimGroupMappingCommand(string? GroupName, string? Role) : ICommand<UpsertScimGroupMappingResult>, ITransactionalRequest;
