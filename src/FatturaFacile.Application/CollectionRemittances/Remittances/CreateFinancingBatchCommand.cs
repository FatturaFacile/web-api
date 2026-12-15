// <copyright file="CreateFinancingBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Creates an invoice advance (SBF) or factoring remittance.</summary>
/// <param name="Input">The remittance.</param>
public sealed record CreateFinancingBatchCommand(RemittanceInput Input) : ICommand<RemittanceBatchDto>, ITransactionalRequest;
