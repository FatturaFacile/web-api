// <copyright file="SimulateArubaReceivedInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Sandbox: makes a supplier invoice arrive through Aruba, addressed to the company, or to the party given when a VAT number or a
/// fiscal code is.
/// </summary>
/// <param name="Country">The country of the receiver, two letters; the country of the company by default.</param>
/// <param name="VatCode">The VAT number of the receiver; the one of the company by default.</param>
/// <param name="FiscalCode">The fiscal code of the receiver; the one of the company by default.</param>
public sealed record SimulateArubaReceivedInvoiceCommand(string? Country, string? VatCode, string? FiscalCode) : ICommand<ArubaTransmissionDto>, ITransactionalRequest;
