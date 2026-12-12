// <copyright file="IReturnLabelGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// The shipping port of the RMA engine (Laravel "ReturnLabelGateway"): books a prepaid return waybill with a carrier and renders the
/// printable label with the scannable RMA barcode.
/// </summary>
public interface IReturnLabelGateway
{
    /// <summary>
    /// Gets the carriers that can book a label.
    /// </summary>
    /// <returns>The carrier codes with their display names.</returns>
    public IReadOnlyDictionary<string, string> Carriers();

    /// <summary>
    /// Books a prepaid waybill for a return.
    /// </summary>
    /// <param name="rmaNumber">The number of the return.</param>
    /// <param name="carrierCode">The carrier.</param>
    /// <returns>The waybill.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The carrier cannot book a label.</exception>
    public ReturnLabel Generate(string rmaNumber, string carrierCode);

    /// <summary>
    /// Renders the printable label of a return that already has a waybill.
    /// </summary>
    /// <param name="rma">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The HTML markup of the label, with the barcodes.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The return has no waybill.</exception>
    public Task<string> RenderAsync(RmaAuthorization rma, CancellationToken cancellationToken);
}
