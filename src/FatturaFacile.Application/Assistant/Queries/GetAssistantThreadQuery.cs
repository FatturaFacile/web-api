// <copyright file="GetAssistantThreadQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Assistant.Dtos;
using MediatR;

namespace FatturaFacile.Application.Assistant.Queries;

/// <summary>
/// Query to retrieve one of the caller's assistant conversation threads with its questions.
/// </summary>
/// <param name="ThreadId">The thread identifier.</param>
public sealed record GetAssistantThreadQuery(Guid ThreadId) : IRequest<AssistantThreadDto>;
