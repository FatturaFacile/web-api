// <copyright file="PreviewFiscalReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Prepares a sale without recording or sending it.</summary>
public sealed record PreviewFiscalReceiptCommand : FiscalReceiptInput, IRequest<FiscalReceiptPreviewDto>;
