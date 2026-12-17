// <copyright file="SubmitProcedureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Submits a draft or rejected procedure for approval.</summary>
/// <param name="Id">The procedure.</param>
public sealed record SubmitProcedureCommand(Guid Id) : ICommand<ProcedureDto>, ITransactionalRequest;
