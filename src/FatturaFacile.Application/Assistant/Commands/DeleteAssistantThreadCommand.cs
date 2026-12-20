// <copyright file="DeleteAssistantThreadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Assistant.Commands;

/// <summary>
/// Command to soft-delete one of the caller's assistant conversation threads.
/// </summary>
/// <param name="ThreadId">The thread identifier.</param>
public sealed record DeleteAssistantThreadCommand(Guid ThreadId) : IRequest;
