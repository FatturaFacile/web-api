// <copyright file="CreateProcessingActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Describes a processing activity as a draft.</summary>
/// <param name="Fields">The fields.</param>
public sealed record CreateProcessingActivityCommand(ProcessingActivityFields Fields) : IRequest<ProcessingActivityDto>;
