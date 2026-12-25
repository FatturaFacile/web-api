// <copyright file="PostCustomsImportBillCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Posts duty and import VAT of a bill; posting twice changes nothing.</summary>
/// <param name="Id">The bill.</param>
public sealed record PostCustomsImportBillCommand(Guid Id) : ICommand<CustomsImportBillDto>, ITransactionalRequest;
