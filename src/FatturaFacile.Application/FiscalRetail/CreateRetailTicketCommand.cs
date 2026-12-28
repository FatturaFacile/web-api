// <copyright file="CreateRetailTicketCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Sells a ticket: promotions applied by the server, total paid with several methods.</summary>
public sealed record CreateRetailTicketCommand : RetailSaleInput, IRequest<RetailTicketResult>;
