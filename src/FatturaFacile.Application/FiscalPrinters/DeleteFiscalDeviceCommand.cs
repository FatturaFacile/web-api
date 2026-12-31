// <copyright file="DeleteFiscalDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Removes a device without an open day; its documents stay on record.</summary>
/// <param name="Id">The device.</param>
public sealed record DeleteFiscalDeviceCommand(Guid Id) : IRequest<bool>;
