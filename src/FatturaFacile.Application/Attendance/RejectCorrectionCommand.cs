// <copyright file="RejectCorrectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Rejects a correction request with a reason.</summary>
public sealed record RejectCorrectionCommand : ICommand<AttCorrectionDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason of the rejection.</summary>
    public Optional<string?> RejectionReason { get; init; }
}
