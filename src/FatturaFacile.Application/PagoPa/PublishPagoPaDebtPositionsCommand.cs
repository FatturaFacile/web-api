// <copyright file="PublishPagoPaDebtPositionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Publishes debt positions to GPD: the positions named by their identifiers and those of the invoices named, which are created from
/// the invoice when the invoice has none under the configuration.
/// </summary>
/// <param name="ConfigId">The configuration the positions are published under.</param>
/// <param name="Ids">The debt positions.</param>
/// <param name="InvoiceIds">The invoices.</param>
/// <param name="NotifyAppIo">Whether the debtors are told on the App IO.</param>
public sealed record PublishPagoPaDebtPositionsCommand(Guid? ConfigId, IReadOnlyList<Guid?>? Ids, IReadOnlyList<Guid?>? InvoiceIds, bool NotifyAppIo)
    : ICommand<IReadOnlyList<PagoPaDebtPositionDto>>, ITransactionalRequest;
