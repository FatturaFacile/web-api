// <copyright file="GetOptOutStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Tells whether a subject objected to the AI processing; any member may ask (Laravel "OptOutController@status"). A kind or a
/// subject the registry does not know simply did not object.
/// </summary>
/// <param name="SubjectType">The kind of the subject.</param>
/// <param name="SubjectId">The subject.</param>
public sealed record GetOptOutStatusQuery(string? SubjectType, string? SubjectId) : IQuery<OptOutStatusDto>;
