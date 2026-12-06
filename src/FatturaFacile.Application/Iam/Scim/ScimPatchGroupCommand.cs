// <copyright file="ScimPatchGroupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Applies SCIM PATCH operations to the membership of a group.
/// </summary>
/// <param name="Id">The group (mapping) identifier.</param>
/// <param name="Operations">The operations.</param>
public sealed record ScimPatchGroupCommand(Guid Id, IReadOnlyList<ScimPatchOperation> Operations) : ICommand<ScimGroupResource>, ITransactionalRequest;
