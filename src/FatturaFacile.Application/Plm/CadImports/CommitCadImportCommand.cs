// <copyright file="CommitCadImportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Writes the first level of an import to the manufacturing bill.</summary>
/// <param name="Id">The session.</param>
public sealed record CommitCadImportCommand(Guid Id) : ICommand<CadImportDto>, ITransactionalRequest;
