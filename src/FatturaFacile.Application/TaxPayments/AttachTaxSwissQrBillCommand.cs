// <copyright file="AttachTaxSwissQrBillCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Links a QR-bill to an installment.</summary>
/// <param name="Id">The plan.</param>
/// <param name="InstallmentId">The installment.</param>
/// <param name="QrPayload">The text of the QR code.</param>
public sealed record AttachTaxSwissQrBillCommand(Guid Id, Guid InstallmentId, string? QrPayload) : ICommand<TaxSwissScheduleDto>, ITransactionalRequest;
