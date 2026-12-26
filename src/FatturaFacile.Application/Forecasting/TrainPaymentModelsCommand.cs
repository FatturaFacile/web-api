// <copyright file="TrainPaymentModelsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Trains the payment behaviour of the customers and dates the open receivables.</summary>
/// <param name="HalfLifeDays">The half-life of the weights; 90 when absent.</param>
/// <param name="LookbackMonths">The history used; 24 months when absent.</param>
public sealed record TrainPaymentModelsCommand(int? HalfLifeDays, int? LookbackMonths) : ICommand<TrainResultDto>, ITransactionalRequest;
