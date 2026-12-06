// <copyright file="ScimReplaceUserCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Replaces the attributes of a provisioned user; setting Active to false suspends the membership.
/// </summary>
/// <param name="Id">The account identifier.</param>
/// <param name="User">The attributes.</param>
public sealed record ScimReplaceUserCommand(Guid Id, ScimUserDraft User) : ICommand<ScimUserResource>, ITransactionalRequest;
