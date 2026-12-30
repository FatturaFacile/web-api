// <copyright file="ExportStatutoryXbrlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Writes, validates and stores the XBRL instance of a dossier.</summary>
/// <param name="Id">The dossier.</param>
public sealed record ExportStatutoryXbrlCommand(Guid Id) : ICommand<StatutoryPackageDto>, ITransactionalRequest;
