// <copyright file="ReasonModal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The dialog asking why a request is rejected.</summary>
/// <param name="DeliveryId">The card.</param>
/// <param name="Title">The heading.</param>
/// <param name="Label">The caption of the input.</param>
/// <param name="Submit">The confirm button.</param>
/// <param name="Cancel">The cancel button.</param>
public sealed record ReasonModal(Guid DeliveryId, string Title, string Label, string Submit, string Cancel);
