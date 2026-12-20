// <copyright file="ImportArubaInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Imports a received invoice as a supplier invoice of the company.</summary>
/// <param name="Id">The received invoice.</param>
public sealed record ImportArubaInvoiceCommand(Guid Id) : ICommand<ArubaTransmissionDto>, ITransactionalRequest;
