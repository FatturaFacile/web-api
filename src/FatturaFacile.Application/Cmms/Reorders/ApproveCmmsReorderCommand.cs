// <copyright file="ApproveCmmsReorderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Approves a pending request and, by default, creates the draft purchase requisition.</summary>
/// <param name="Id">The request.</param>
/// <param name="Convert">Whether to create the requisition.</param>
public sealed record ApproveCmmsReorderCommand(Guid Id, bool Convert) : ICommand<CmmsReorderRequestDto>, ITransactionalRequest;
