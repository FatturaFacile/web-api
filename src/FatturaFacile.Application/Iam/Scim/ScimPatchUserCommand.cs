// <copyright file="ScimPatchUserCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Applies SCIM PATCH operations to a provisioned user (the usual use is setting active to false).
/// </summary>
/// <param name="Id">The account identifier.</param>
/// <param name="Operations">The operations.</param>
public sealed record ScimPatchUserCommand(Guid Id, IReadOnlyList<ScimPatchOperation> Operations) : ICommand<ScimUserResource>, ITransactionalRequest;
