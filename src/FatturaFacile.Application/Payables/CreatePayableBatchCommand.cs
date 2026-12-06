// <copyright file="CreatePayableBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Prepares a draft payment batch with the ticked items and credit notes and reserves them.
/// </summary>
/// <param name="Criteria">The body of the request.</param>
public sealed record CreatePayableBatchCommand(PayableBatchCriteriaInput Criteria) : ICommand<PayableBatchDto>, ITransactionalRequest;
