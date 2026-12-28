// <copyright file="VcardIssues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Why a business card cannot be built yet; the client translates the codes.</summary>
public static class VcardIssues
{
    /// <summary>Neither a person nor a company is named.</summary>
    public const string NameMissing = "name_missing";

    /// <summary>The e-mail address is not one.</summary>
    public const string EmailInvalid = "email_invalid";
}
