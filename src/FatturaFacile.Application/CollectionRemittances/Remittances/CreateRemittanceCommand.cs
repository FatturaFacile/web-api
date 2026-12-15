// <copyright file="CreateRemittanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Creates a remittance: draws the credit line, books the presentation and writes the bank file.</summary>
/// <param name="Input">The remittance.</param>
public sealed record CreateRemittanceCommand(RemittanceInput Input) : ICommand<RemittanceBatchDto>, ITransactionalRequest;
