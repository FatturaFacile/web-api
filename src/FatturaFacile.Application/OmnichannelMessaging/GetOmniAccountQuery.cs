// <copyright file="GetOmniAccountQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>One account.</summary>
/// <param name="Id">The account.</param>
public sealed record GetOmniAccountQuery(Guid Id) : IRequest<OmniAccountDto>;
