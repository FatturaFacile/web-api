// <copyright file="ListOmniAssigneesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The active members a conversation can be assigned to.</summary>
public sealed record ListOmniAssigneesQuery : IRequest<IReadOnlyList<OmniOperatorDto>>;
