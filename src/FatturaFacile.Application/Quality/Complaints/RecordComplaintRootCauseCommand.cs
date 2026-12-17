// <copyright file="RecordComplaintRootCauseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Records the root cause of a complaint.</summary>
public sealed record RecordComplaintRootCauseCommand : ICommand<ComplaintDto>, ITransactionalRequest
{
    /// <summary>Gets the complaint.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the root cause.</summary>
    public Optional<string?> RootCause { get; init; }
}
