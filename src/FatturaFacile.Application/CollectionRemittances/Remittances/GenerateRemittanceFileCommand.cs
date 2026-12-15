// <copyright file="GenerateRemittanceFileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Generates the files of a remittance again.</summary>
/// <param name="Id">The remittance.</param>
public sealed record GenerateRemittanceFileCommand(Guid Id) : ICommand<RemittanceBatchDto>, ITransactionalRequest;
