// <copyright file="SettleMaturedRemittancesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Collects the receivables whose due date and grace days have passed.</summary>
/// <param name="AsOf">The settlement day; today by default.</param>
/// <param name="BatchId">The only remittance to settle.</param>
public sealed record SettleMaturedRemittancesCommand(DateOnly? AsOf, Guid? BatchId) : ICommand<SettlementSummaryDto>, ITransactionalRequest;
