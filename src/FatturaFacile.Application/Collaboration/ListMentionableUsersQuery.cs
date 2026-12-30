// <copyright file="ListMentionableUsersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The members a comment can mention, at most 20.</summary>
/// <param name="Term">Part of the name or e-mail address.</param>
public sealed record ListMentionableUsersQuery(string? Term) : IRequest<IReadOnlyList<CollaborationMentionableUserDto>>;
