// <copyright file="SubmitRemittanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Marks a remittance as sent to the bank.</summary>
/// <param name="Id">The remittance.</param>
public sealed record SubmitRemittanceCommand(Guid Id) : ICommand<RemittanceBatchDto>, ITransactionalRequest;
