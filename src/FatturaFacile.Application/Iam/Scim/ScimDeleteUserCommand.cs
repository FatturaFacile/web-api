// <copyright file="ScimDeleteUserCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Deprovisions a user: the membership of the tenant is removed, the account is kept.
/// </summary>
/// <param name="Id">The account identifier.</param>
public sealed record ScimDeleteUserCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
