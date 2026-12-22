// <copyright file="ListAssistantThreadsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Assistant.Dtos;
using MediatR;

namespace FatturaFacile.Application.Assistant.Queries;

/// <summary>
/// Query to list the caller's latest assistant conversation threads (up to 50).
/// </summary>
public sealed record ListAssistantThreadsQuery : IRequest<IReadOnlyList<AssistantThreadDto>>;
