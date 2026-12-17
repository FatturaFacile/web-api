// <copyright file="StartAuditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Starts a planned audit.</summary>
/// <param name="Id">The audit.</param>
public sealed record StartAuditCommand(Guid Id) : ICommand<AuditDto>, ITransactionalRequest;
