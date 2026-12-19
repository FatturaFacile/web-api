// <copyright file="CreateFolderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Creates a folder (owners and administrators).</summary>
/// <param name="Name">The name.</param>
/// <param name="ParentId">The parent folder.</param>
/// <param name="AccessRoles">The roles allowed in the folder; none opens it to every role.</param>
public sealed record CreateFolderCommand(string? Name, Guid? ParentId, IReadOnlyList<string>? AccessRoles)
    : ICommand<DmsFolderDto>, ITransactionalRequest;
