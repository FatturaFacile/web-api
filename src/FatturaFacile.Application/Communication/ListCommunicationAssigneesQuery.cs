// <copyright file="ListCommunicationAssigneesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OmnichannelMessaging;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>The members a conversation can be assigned to.</summary>
public sealed record ListCommunicationAssigneesQuery : IRequest<IReadOnlyList<OmniOperatorDto>>;
