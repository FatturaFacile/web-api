// <copyright file="GetArubaFinancialCommunicationProofQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the proof of preservation (PDD) of a financial communication.</summary>
/// <param name="Id">The communication.</param>
public sealed record GetArubaFinancialCommunicationProofQuery(Guid Id) : IRequest<ArubaFileDto>;
