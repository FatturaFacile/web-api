// <copyright file="FpaKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// The counters of the envelope cockpit, over every envelope of the tenant.
/// </summary>
/// <param name="Ready">Validated or signed.</param>
/// <param name="Transmitted">Queued or transmitted.</param>
/// <param name="Delivered">Delivered.</param>
/// <param name="Undelivered">Not delivered.</param>
/// <param name="Rejected">Rejected.</param>
/// <param name="InboundToProcess">Received and not processed.</param>
public sealed record FpaKpiDto(int Ready, int Transmitted, int Delivered, int Undelivered, int Rejected, int InboundToProcess);
