// <copyright file="VerifyCrmSourceSubscriptionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Answers the subscription check of an advertising platform on a source.</summary>
/// <param name="SourceId">The source.</param>
/// <param name="Mode">The mode.</param>
/// <param name="Challenge">The challenge.</param>
/// <param name="VerifyToken">The token.</param>
public sealed record VerifyCrmSourceSubscriptionQuery(Guid SourceId, string? Mode, string? Challenge, string? VerifyToken) : IQuery<string>;
