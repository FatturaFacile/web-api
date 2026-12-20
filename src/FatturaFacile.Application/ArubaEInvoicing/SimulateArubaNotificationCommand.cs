// <copyright file="SimulateArubaNotificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Sandbox: makes the SDI send a notification about an invoice, as Aruba would pass it on.</summary>
/// <param name="TransmissionId">The invoice.</param>
/// <param name="NotificationType">The type of the notification, see <see cref="Domain.ArubaEInvoicing.ArubaNotificationTypes.Simulable"/>.</param>
public sealed record SimulateArubaNotificationCommand(Guid? TransmissionId, string? NotificationType) : ICommand<ArubaTransmissionDto>, ITransactionalRequest;
