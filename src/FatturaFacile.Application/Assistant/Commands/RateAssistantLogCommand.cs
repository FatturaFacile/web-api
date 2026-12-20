// <copyright file="RateAssistantLogCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Assistant.Dtos;
using MediatR;

namespace FatturaFacile.Application.Assistant.Commands;

/// <summary>
/// Command to rate an assistant answer log with optional feedback comment.
/// </summary>
/// <param name="LogId">The question log identifier.</param>
/// <param name="Rating">The rating ("helpful" or "not_helpful").</param>
/// <param name="Comment">The optional comment.</param>
public sealed record RateAssistantLogCommand(Guid LogId, string Rating, string? Comment) : IRequest<AssistantLogDto>;
