// <copyright file="UnmaskPiiCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Pii;

/// <summary>
/// Reveals a masked personal data field; the justification is recorded in the security audit trail.
/// </summary>
/// <param name="EntityType">The kind of record (one of the types of <see cref="IPiiFieldReader"/>).</param>
/// <param name="EntityId">The record identifier.</param>
/// <param name="Field">The field name.</param>
/// <param name="Justification">Why the value is needed (10 to 500 characters).</param>
public sealed record UnmaskPiiCommand(string? EntityType, string? EntityId, string? Field, string? Justification)
    : ICommand<UnmaskedPiiDto>, ITransactionalRequest;
