// <copyright file="AutoLinkCustomsInvoicesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Links the invoices whose number is a reference of the declaration.</summary>
/// <param name="Id">The declaration.</param>
public sealed record AutoLinkCustomsInvoicesCommand(Guid Id) : ICommand<CustomsAutoLinkDto>, ITransactionalRequest;
