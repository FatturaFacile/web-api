// <copyright file="CreateGovAuditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Plans an internal audit.</summary>
/// <param name="Input">The fields.</param>
public sealed record CreateGovAuditCommand(GovAuditInput Input)
    : ICommand<GovAuditDto>, ITransactionalRequest;
