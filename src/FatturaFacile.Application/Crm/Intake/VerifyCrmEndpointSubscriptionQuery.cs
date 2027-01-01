// <copyright file="VerifyCrmEndpointSubscriptionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Answers the subscription check of a platform on a web-to-lead address.</summary>
/// <param name="Token">The token of the address.</param>
/// <param name="Mode">The mode.</param>
/// <param name="Challenge">The challenge.</param>
/// <param name="VerifyToken">The token to verify.</param>
public sealed record VerifyCrmEndpointSubscriptionQuery(string Token, string? Mode, string? Challenge, string? VerifyToken) : IQuery<string>;
