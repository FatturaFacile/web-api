// <copyright file="ListBiMembersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The active members of the company a record can be shared with.</summary>
public sealed record ListBiMembersQuery : IQuery<IReadOnlyList<BiMemberDto>>;
