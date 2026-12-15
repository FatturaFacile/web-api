// <copyright file="RecallRemittanceItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Recalls a receivable before the bank collects it.</summary>
/// <param name="ItemId">The receivable.</param>
public sealed record RecallRemittanceItemCommand(Guid ItemId) : ICommand<RemittanceItemDto>, ITransactionalRequest;
