// <copyright file="GetOaiConfigurationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Shows a configuration.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetOaiConfigurationQuery(Guid Id) : IRequest<OaiConfigurationDto>;
