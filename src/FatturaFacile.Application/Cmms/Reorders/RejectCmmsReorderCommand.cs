// <copyright file="RejectCmmsReorderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Refuses a pending request.</summary>
/// <param name="Id">The request.</param>
/// <param name="Reason">The reason, added to the notes.</param>
public sealed record RejectCmmsReorderCommand(Guid Id, string? Reason) : ICommand<CmmsReorderRequestDto>, ITransactionalRequest;
