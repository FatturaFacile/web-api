// <copyright file="ScimReplaceGroupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Replaces the membership of a group. The name of a group is its identity in the mapping and is not renamed.
/// </summary>
/// <param name="Id">The group (mapping) identifier.</param>
/// <param name="MemberIds">The complete list of users in the group.</param>
public sealed record ScimReplaceGroupCommand(Guid Id, IReadOnlyList<Guid> MemberIds) : ICommand<ScimGroupResource>, ITransactionalRequest;
