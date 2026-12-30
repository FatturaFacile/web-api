// <copyright file="GenerateStatutoryCashFlowCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Builds the cash flow statement of a dossier with generated statements.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="Method">indirect or direct; the dossier's when <see langword="null"/>.</param>
public sealed record GenerateStatutoryCashFlowCommand(Guid Id, string? Method) : ICommand<DossierDetailDto>, ITransactionalRequest;
