// <copyright file="TrainResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The outcome of a training.</summary>
/// <param name="ModelsTrained">The customers with a model.</param>
/// <param name="InvoicesUpdated">The open invoices dated.</param>
public sealed record TrainResultDto(int ModelsTrained, int InvoicesUpdated);
