// <copyright file="RmaLabelIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Lifecycle;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// Books the prepaid return waybill of an approved return with the carrier, stores the tracking number, the barcode and the label address
/// on the return and moves it to in transit (Laravel "ReturnLabelIssuer"). It runs in the unit of work of the command.
/// </summary>
/// <param name="gateway">The shipping port.</param>
/// <param name="machine">The lifecycle of the return.</param>
/// <param name="documents">The documents linked to a return.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RmaLabelIssuer(
    IReturnLabelGateway gateway,
    RmaStateMachine machine,
    IRepository<RmaLinkedDocument> documents,
    ITenantProvider tenants)
{
    /// <summary>The start of the route of the printable label of a return.</summary>
    public const string LabelRoutePrefix = "/api/v1/rma-engine/rmas/";

    /// <summary>The end of the route of the printable label of a return.</summary>
    public const string LabelRouteSuffix = "/label";

    /// <summary>
    /// Books the waybill of an approved return.
    /// </summary>
    /// <param name="rma">The approved return.</param>
    /// <param name="carrierCode">The carrier.</param>
    /// <param name="actorId">The user who books the label.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the waybill is stored.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The return is not approved, or the carrier cannot book a label.</exception>
    public Task IssueAsync(RmaAuthorization rma, string carrierCode, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        ArgumentNullException.ThrowIfNull(carrierCode);
        return IssueCoreAsync(rma, carrierCode, actorId, cancellationToken);
    }

    private async Task IssueCoreAsync(RmaAuthorization rma, string carrierCode, Guid? actorId, CancellationToken cancellationToken)
    {
        if (!string.Equals(rma.Status, RmaEngineStatuses.Approved, StringComparison.Ordinal))
        {
            throw RmaEngineErrors.NotApproved();
        }

        var label = gateway.Generate(rma.RmaNumber, carrierCode);
        rma.AttachLabel(label.CarrierCode, label.TrackingNumber, label.Barcode, LabelRoutePrefix + rma.Id.ToString("D", CultureInfo.InvariantCulture) + LabelRouteSuffix);
        var meta = JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal) { ["carrier_code"] = label.CarrierCode, ["tracking_url"] = label.TrackingUrl });
        var document = new RmaLinkedDocument(rma.Id, RmaEngineDocumentTypes.ReturnLabel, label.TrackingNumber, meta);
        document.AssignTenant(tenants.TenantId);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal) { ["carrier_code"] = label.CarrierCode, ["tracking_number"] = label.TrackingNumber };
        await machine.TransitionAsync(rma, RmaEngineStatuses.InTransit, actorId, metadata, cancellationToken).ConfigureAwait(false);
    }
}
