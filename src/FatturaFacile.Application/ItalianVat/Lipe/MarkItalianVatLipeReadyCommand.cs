// <copyright file="MarkItalianVatLipeReadyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Declares the file ready for transmission. Not transactional: the refreshed reconciliation is kept when the request is
/// refused.
/// </summary>
/// <param name="Id">The identifier.</param>
public sealed record MarkItalianVatLipeReadyCommand(Guid Id) : ICommand<ItalianVatLipeDto>;
