// <copyright file="RetryFiscalClosureTransmissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Sends a pending or rejected Italian closure again.</summary>
/// <param name="Id">The closure.</param>
public sealed record RetryFiscalClosureTransmissionCommand(Guid Id) : IRequest<FiscalClosureDto>;
