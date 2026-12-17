// <copyright file="ReplyComplaintCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Records the reply sent to the customer.</summary>
public sealed record ReplyComplaintCommand : ICommand<ComplaintDto>, ITransactionalRequest
{
    /// <summary>Gets the complaint.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reply.</summary>
    public Optional<string?> ReplyText { get; init; }
}
