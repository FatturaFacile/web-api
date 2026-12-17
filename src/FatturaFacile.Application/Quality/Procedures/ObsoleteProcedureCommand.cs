// <copyright file="ObsoleteProcedureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Withdraws an approved procedure.</summary>
/// <param name="Id">The procedure.</param>
public sealed record ObsoleteProcedureCommand(Guid Id) : ICommand<ProcedureDto>, ITransactionalRequest;
