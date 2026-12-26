// <copyright file="DeleteOaiConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Deletes a configuration at the service and locally.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteOaiConfigurationCommand(Guid Id) : IRequest<bool>;
