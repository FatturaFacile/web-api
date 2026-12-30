// <copyright file="GetFiscalReceiptQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Shows a fiscal document.</summary>
/// <param name="Id">The document.</param>
public sealed record GetFiscalReceiptQuery(Guid Id) : IRequest<FiscalReceiptDto>;
