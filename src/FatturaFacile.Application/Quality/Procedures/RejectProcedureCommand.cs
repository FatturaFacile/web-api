// <copyright file="RejectProcedureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Rejects a pending procedure with the reason.</summary>
public sealed record RejectProcedureCommand : ICommand<ProcedureDto>, ITransactionalRequest
{
    /// <summary>Gets the procedure.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
