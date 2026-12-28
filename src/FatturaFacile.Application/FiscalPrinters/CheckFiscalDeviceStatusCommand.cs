// <copyright file="CheckFiscalDeviceStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Asks a device for its status and stores it.</summary>
/// <param name="Id">The device.</param>
public sealed record CheckFiscalDeviceStatusCommand(Guid Id) : IRequest<FiscalDeviceStatusDto>;
