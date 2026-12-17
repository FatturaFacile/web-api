// <copyright file="CompleteAuditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Completes a running audit whose checklist is assessed.</summary>
/// <param name="Id">The audit.</param>
/// <param name="Summary">The closing summary.</param>
public sealed record CompleteAuditCommand(Guid Id, Optional<string?> Summary) : ICommand<AuditDto>, ITransactionalRequest;
