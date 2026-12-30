// <copyright file="SaveShareCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Shares a record with a member, or changes the permission.</summary>
/// <param name="ResourceType">The resource type.</param>
/// <param name="ResourceId">The resource.</param>
/// <param name="UserId">The member.</param>
/// <param name="Permission">view or edit.</param>
public sealed record SaveShareCommand(string? ResourceType, Guid? ResourceId, Guid? UserId, string? Permission) : ICommand<ShareDto>, ITransactionalRequest;
