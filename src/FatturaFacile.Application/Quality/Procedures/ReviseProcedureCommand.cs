// <copyright file="ReviseProcedureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Creates the next draft version of an approved procedure.</summary>
/// <param name="Id">The procedure.</param>
public sealed record ReviseProcedureCommand(Guid Id) : ICommand<ProcedureDto>, ITransactionalRequest;
