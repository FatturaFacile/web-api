// <copyright file="ListSessionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Lists the active sessions of the signed-in user, most recently used first.
/// </summary>
public sealed record ListSessionsQuery : IQuery<IReadOnlyList<UserSessionDto>>;
