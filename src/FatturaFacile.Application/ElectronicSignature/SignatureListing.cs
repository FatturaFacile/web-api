// <copyright file="SignatureListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The grid columns of the electronic signature listings.</summary>
public static class SignatureListing
{
    /// <summary>Gets the columns of the envelopes.</summary>
    public static GridColumnMap<SignatureEnvelope> Envelopes { get; } = new GridColumnMap<SignatureEnvelope>()
        .Add("id", x => x.Id)
        .Add("title", x => x.Title)
        .Add("verification_code", x => x.VerificationCode)
        .Add("status", x => x.Status)
        .Add("required_level", x => x.RequiredLevel)
        .Add("jurisdiction", x => x.Jurisdiction)
        .Add("provider", x => x.Provider)
        .Add("signable_type", x => x.SignableType)
        .Add("signable_id", x => x.SignableId)
        .Add("created_at", x => x.CreatedAt)
        .Add("expires_at", x => x.ExpiresAt);
}
