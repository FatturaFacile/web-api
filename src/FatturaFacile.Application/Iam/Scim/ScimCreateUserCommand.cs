// <copyright file="ScimCreateUserCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Provisions a user: creates the account (or reuses the one with the same e-mail address) and its membership.
/// </summary>
/// <param name="User">The attributes.</param>
public sealed record ScimCreateUserCommand(ScimUserDraft User) : ICommand<ScimWriteResult<ScimUserResource>>, ITransactionalRequest;
