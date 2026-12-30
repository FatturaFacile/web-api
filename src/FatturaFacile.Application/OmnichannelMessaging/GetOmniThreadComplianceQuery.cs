// <copyright file="GetOmniThreadComplianceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The consent and compliance state of the customer of a conversation.</summary>
/// <param name="Id">The conversation.</param>
public sealed record GetOmniThreadComplianceQuery(Guid Id) : IRequest<OmniComplianceDto>;
