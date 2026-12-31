// <copyright file="ListIntercompanyPartyLinksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Lists the party links of a group.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ListIntercompanyPartyLinksQuery(Guid GroupId) : IRequest<IReadOnlyList<IntercompanyPartyLinkDto>>;
