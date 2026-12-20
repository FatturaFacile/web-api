// <copyright file="GetPreservationDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Reads the figures of the digital preservation of the company.</summary>
public sealed record GetPreservationDashboardQuery : IRequest<PreservationDashboardDto>;
