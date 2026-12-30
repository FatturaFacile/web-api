// <copyright file="CancelPaymentLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Withdraws an open link so that another can be created.</summary>
/// <param name="Id">The link.</param>
public sealed record CancelPaymentLinkCommand(Guid Id) : ICommand<PaymentLinkDto>, ITransactionalRequest;
