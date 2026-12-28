// <copyright file="GetOmniEntityContextQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The messaging context of a record.</summary>
/// <param name="EntityType">The record type.</param>
/// <param name="EntityId">The record.</param>
public sealed record GetOmniEntityContextQuery(string EntityType, Guid EntityId) : IRequest<OmniEntityContextDto>;
