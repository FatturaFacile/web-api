// <copyright file="CancelAuditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Cancels a planned or running audit.</summary>
/// <param name="Id">The audit.</param>
public sealed record CancelAuditCommand(Guid Id) : ICommand<AuditDto>, ITransactionalRequest;
