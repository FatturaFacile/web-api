// <copyright file="CreateProcessingActivityVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Starts a new draft from a final or superseded version.</summary>
/// <param name="Id">The version.</param>
public sealed record CreateProcessingActivityVersionCommand(Guid Id) : IRequest<ProcessingActivityDto>;
