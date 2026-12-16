// <copyright file="ScanEventRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Workflows;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// The rules of a submitted event.
/// </summary>
public static class ScanEventRules
{
    /// <summary>The longest client event identifier.</summary>
    public const int ClientEventMaxLength = 64;

    /// <summary>Checks one event.</summary>
    /// <param name="input">The event.</param>
    /// <returns>The invalid fields.</returns>
    public static IEnumerable<(string Field, string Message)> Check(ScanEventInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return CheckCore(input);
    }

    private static IEnumerable<(string Field, string Message)> CheckCore(ScanEventInput input)
    {
        var uuid = input.ClientEventUuid;
        if (string.IsNullOrEmpty(uuid) || uuid.Length > ClientEventMaxLength || !uuid.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or ':' or '-'))
        {
            yield return ("client_event_uuid", "The client_event_uuid field is required and may hold up to 64 letters, digits, dots, underscores, colons and dashes.");
        }

        if (string.IsNullOrWhiteSpace(input.DeviceUid) || input.DeviceUid.Length > 80)
        {
            yield return ("device_uid", "The device_uid field is required and must not be greater than 80 characters.");
        }

        if (input.SequenceNumber < 0)
        {
            yield return ("sequence_number", "The sequence_number field must be at least 0.");
        }

        if (input.Workflow is null || !WmsScanWorkflows.Guided.Contains(input.Workflow, StringComparer.Ordinal))
        {
            yield return ("workflow", "The selected workflow is invalid.");
        }

        var burst = string.Equals(input.Operation, "burst", StringComparison.Ordinal);
        if (input.Operation is not null && !burst && !string.Equals(input.Operation, "commit", StringComparison.Ordinal))
        {
            yield return ("operation", "The selected operation is invalid.");
        }

        if (burst && !string.Equals(input.Workflow, WmsScanWorkflows.InventoryCount, StringComparison.Ordinal))
        {
            yield return ("operation", "Only a count takes a burst.");
        }

        if (input.Payload is null)
        {
            yield return ("payload", "The payload field is required.");
            yield break;
        }

        // A transfer shipment or receipt confirms the lines scanned so far: no scan of its own.
        if (string.IsNullOrWhiteSpace(input.Payload.Scan) && input.Payload.Scans is not { Count: > 0 } && !string.Equals(input.Payload.Leg, "ship", StringComparison.Ordinal) && !string.Equals(input.Payload.Leg, "receive", StringComparison.Ordinal))
        {
            yield return ("payload.scan", "The scan field is required.");
        }

        foreach (var (field, message) in ScanFlowDataRules.Check(input.Payload))
        {
            yield return ("payload." + field, message);
        }
    }
}
