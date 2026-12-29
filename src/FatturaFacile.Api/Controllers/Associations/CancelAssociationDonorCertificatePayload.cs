// <copyright file="CancelAssociationDonorCertificatePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Why a certificate is cancelled.</summary>
public sealed record CancelAssociationDonorCertificatePayload
{
    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }
}
