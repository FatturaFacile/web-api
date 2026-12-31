// <copyright file="UpdateProcessingActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Changes a draft.</summary>
/// <param name="Id">The version.</param>
/// <param name="Fields">The sent fields.</param>
public sealed record UpdateProcessingActivityCommand(Guid Id, ProcessingActivityFields Fields) : IRequest<ProcessingActivityDto>;
