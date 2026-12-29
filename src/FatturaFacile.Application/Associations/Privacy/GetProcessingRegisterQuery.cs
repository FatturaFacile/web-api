// <copyright file="GetProcessingRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Builds the register of the processing activities in force.</summary>
public sealed record GetProcessingRegisterQuery : IRequest<ProcessingRegisterDto>;
