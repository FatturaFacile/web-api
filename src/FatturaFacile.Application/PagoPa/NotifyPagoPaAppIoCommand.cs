// <copyright file="NotifyPagoPaAppIoCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Tells the debtor of a published debt position about its payment notice on the App IO. The debtor is told once; nothing is sent when
/// the position is not published, the debtor has no fiscal code of a person, or the configuration has no service and key on the App IO.
/// </summary>
/// <param name="Id">The debt position.</param>
public sealed record NotifyPagoPaAppIoCommand(Guid Id) : ICommand<PagoPaDebtPositionDto>;
