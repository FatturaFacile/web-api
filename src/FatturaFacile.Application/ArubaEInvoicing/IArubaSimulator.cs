// <copyright file="IArubaSimulator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The hooks of the in-process Aruba service that let tests and demos make Aruba publish documents.</summary>
public interface IArubaSimulator
{
    /// <summary>Makes an invoice appear among the received ones, with its file.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The invoice as Aruba lists it.</returns>
    public ArubaRemoteInvoice PublishReceivedInvoice(ArubaSimulatedInvoice invoice);

    /// <summary>Makes a notification of the SDI appear for an invoice; the state of the invoice follows it.</summary>
    /// <param name="direction">The direction of the invoice.</param>
    /// <param name="arubaId">The identifier of the invoice at Aruba.</param>
    /// <param name="notification">The notification.</param>
    public void PublishNotification(string direction, string arubaId, ArubaNotificationFile notification);

    /// <summary>Makes a company appear among the companies managed through an account.</summary>
    /// <param name="username">The user name of the account.</param>
    /// <param name="multicedente">The company.</param>
    public void PublishMulticedente(string username, ArubaRemoteMulticedente multicedente);
}
