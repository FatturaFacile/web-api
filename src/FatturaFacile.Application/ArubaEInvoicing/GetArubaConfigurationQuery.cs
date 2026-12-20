// <copyright file="GetArubaConfigurationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Shows the configuration of the company, without its secrets.</summary>
public sealed record GetArubaConfigurationQuery : IRequest<ArubaConfigurationDto>;
