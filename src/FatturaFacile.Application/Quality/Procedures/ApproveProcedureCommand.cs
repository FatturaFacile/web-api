// <copyright file="ApproveProcedureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Approves a pending procedure; the previous approved version becomes obsolete.</summary>
/// <param name="Id">The procedure.</param>
public sealed record ApproveProcedureCommand(Guid Id) : ICommand<ProcedureDto>, ITransactionalRequest;
