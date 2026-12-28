// <copyright file="SupplierMasterErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The errors of the supplier master.</summary>
public static class SupplierMasterErrors
{
    /// <summary>Builds the error of a certificate that does not exist.</summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException CertificationMissing() => new("supplier_certification_not_found", "The certificate does not exist.", parameters: null);

    /// <summary>Builds the error of an onboarding that does not exist.</summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException OnboardingMissing() => new("supplier_onboarding_not_found", "The onboarding does not exist.", parameters: null);

    /// <summary>Builds the error of an override that does not exist.</summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException OverrideMissing() => new("supplier_override_not_found", "The override does not exist.", parameters: null);
}
