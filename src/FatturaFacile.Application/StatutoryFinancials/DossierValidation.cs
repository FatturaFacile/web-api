// <copyright file="DossierValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Withdraws the validation of a dossier whose content changed.</summary>
public static class DossierValidation
{
    /// <summary>Forgets the validated instance, so that the dossier cannot be locked or filed with it.</summary>
    /// <param name="dossier">The dossier.</param>
    public static void Invalidate(StatutoryDossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        dossier.ValidatedAt = null;
        dossier.ValidationStatus = StatutoryVocabulary.ValidationNotRun;
        dossier.XbrlArtifactId = null;
        if (string.Equals(dossier.Status, StatutoryVocabulary.Validated, StringComparison.Ordinal))
        {
            dossier.Status = StatutoryVocabulary.Reclassified;
        }
    }
}
