// <copyright file="UpdateProcedureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Changes a draft or rejected procedure; code and version never change.</summary>
public sealed record UpdateProcedureCommand : ProcedureFields, ICommand<ProcedureDto>, ITransactionalRequest
{
    /// <summary>Gets the procedure.</summary>
    public Guid Id { get; init; }
}
