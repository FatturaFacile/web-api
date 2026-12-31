// <copyright file="FinalizeProcessingActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Freezes a draft; the final version it replaces becomes superseded.</summary>
/// <param name="Id">The version.</param>
public sealed record FinalizeProcessingActivityCommand(Guid Id) : IRequest<ProcessingActivityDto>;
