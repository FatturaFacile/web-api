// <copyright file="InvoiceRtiBillingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Issues the invoice of an approved billing.</summary>
/// <param name="Id">The identifier.</param>
public sealed record InvoiceRtiBillingCommand(Guid Id) : ICommand<RtiBillingDto>, ITransactionalRequest;
