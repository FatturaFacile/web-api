// <copyright file="ListDueOmniFallbacksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The messages of every company that are still undelivered after the delay of their account.</summary>
public sealed record ListDueOmniFallbacksQuery : IRequest<IReadOnlyList<OmniFallbackCandidate>>;
