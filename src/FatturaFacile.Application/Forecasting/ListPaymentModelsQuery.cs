// <copyright file="ListPaymentModelsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Lists the payment behaviour of the customers, the worst first.</summary>
public sealed record ListPaymentModelsQuery : IQuery<IReadOnlyList<PaymentBehaviorDto>>;
