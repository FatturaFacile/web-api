// <copyright file="RefreshOaiConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads a configuration again from the service.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RefreshOaiConfigurationCommand(Guid Id) : IRequest<OaiConfigurationDto>;
