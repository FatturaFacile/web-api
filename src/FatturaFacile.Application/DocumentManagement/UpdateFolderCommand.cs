// <copyright file="UpdateFolderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Renames or moves a folder, or changes the roles allowed in it (owners and administrators); the parent and the roles change only when they are sent.</summary>
/// <param name="Id">The folder.</param>
/// <param name="Name">The new name.</param>
/// <param name="ParentId">The new parent folder; null moves the folder to the top.</param>
/// <param name="AccessRoles">The new roles allowed in the folder; null or none opens it to every role.</param>
public sealed record UpdateFolderCommand(Guid Id, string? Name, Optional<Guid?> ParentId, Optional<IReadOnlyList<string>?> AccessRoles)
    : ICommand<DmsFolderDto>, ITransactionalRequest;
