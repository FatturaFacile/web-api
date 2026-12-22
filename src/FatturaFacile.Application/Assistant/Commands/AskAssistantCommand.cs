// <copyright file="AskAssistantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Assistant.Dtos;
using MediatR;

namespace FatturaFacile.Application.Assistant.Commands;

/// <summary>
/// Command to ask the assistant a natural-language question.
/// </summary>
/// <param name="Question">The natural-language question.</param>
/// <param name="ThreadId">The optional existing thread identifier.</param>
public sealed record AskAssistantCommand(string Question, Guid? ThreadId) : IRequest<AssistantAnswerDto>;
