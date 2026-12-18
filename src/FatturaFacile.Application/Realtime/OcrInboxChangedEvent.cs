// <copyright file="OcrInboxChangedEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Realtime;

/// <summary>
/// Payload of <see cref="RealtimeEventNames.OcrInboxChanged"/>.
/// </summary>
/// <param name="JobId">The extraction job.</param>
/// <param name="Status">The extraction status (for example "ready" or "failed").</param>
/// <param name="DocumentCategory">The detected document category.</param>
/// <param name="Confidence">The extraction confidence (0..1).</param>
public sealed record OcrInboxChangedEvent(string JobId, string Status, string DocumentCategory, double Confidence);
