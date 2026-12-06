// <copyright file="ScimCreateGroupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Provisions a group: a mapping with the default role (change it in the security settings), with its members.
/// </summary>
/// <param name="DisplayName">The group name.</param>
/// <param name="MemberIds">The users in the group.</param>
public sealed record ScimCreateGroupCommand(string? DisplayName, IReadOnlyList<Guid> MemberIds) : ICommand<ScimWriteResult<ScimGroupResource>>, ITransactionalRequest;
