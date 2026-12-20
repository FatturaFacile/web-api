// <copyright file="GetPreservationConfigurationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Reads the digital preservation configuration of the company.</summary>
public sealed record GetPreservationConfigurationQuery : IRequest<PreservationConfigurationDto>;
