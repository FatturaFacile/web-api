// <copyright file="OmniFallbackCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A message whose SMS fallback is due.</summary>
/// <param name="TenantId">The company.</param>
/// <param name="MessageId">The message.</param>
public sealed record OmniFallbackCandidate(Guid TenantId, Guid MessageId);
