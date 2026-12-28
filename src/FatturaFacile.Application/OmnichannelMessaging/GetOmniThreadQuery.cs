// <copyright file="GetOmniThreadQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>One conversation.</summary>
/// <param name="Id">The conversation.</param>
public sealed record GetOmniThreadQuery(Guid Id) : IRequest<OmniThreadDto>;
