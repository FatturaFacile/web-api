// <copyright file="BatchSendSelfInvoicesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Sends several self-invoices to SDI, one at a time: one failure does not stop the others.</summary>
/// <param name="Ids">Between one and fifty self-invoices.</param>
public sealed record BatchSendSelfInvoicesCommand(IReadOnlyList<string>? Ids) : ICommand<BatchSendResultDto>;
