// <copyright file="TestFiscalDeviceConnectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Checks that a device answers.</summary>
/// <param name="Id">The device.</param>
public sealed record TestFiscalDeviceConnectionCommand(Guid Id) : IRequest<FiscalConnectionTestDto>;
