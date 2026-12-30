// <copyright file="RefreshOaiEreportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads a French report again from the service.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RefreshOaiEreportCommand(Guid Id) : IRequest<OaiEreportDto>;
