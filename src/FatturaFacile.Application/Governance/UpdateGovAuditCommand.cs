// <copyright file="UpdateGovAuditCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes an internal audit.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The fields sent.</param>
public sealed record UpdateGovAuditCommand(Guid Id, GovAuditInput Input)
    : ICommand<GovAuditDto>, ITransactionalRequest;
