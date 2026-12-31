// <copyright file="GetSdsAudienceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Tells whom a revision would reach.</summary>
/// <param name="RevisionId">The RevisionId.</param>
public sealed record GetSdsAudienceQuery(Guid RevisionId) : IQuery<SdsAudienceDto>;
