// <copyright file="GetSelfOptOutQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Tells whether the signed-in user objected to the AI processing of the own requests (Laravel "OptOutController@showSelf").
/// </summary>
public sealed record GetSelfOptOutQuery : IQuery<OptOutStatusDto>;
