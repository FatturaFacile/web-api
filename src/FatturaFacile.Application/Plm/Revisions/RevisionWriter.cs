// <copyright file="RevisionWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Copies the sent fields to a revision.</summary>
public static class RevisionWriter
{
    /// <summary>Applies the form, except the lifecycle state.</summary>
    /// <param name="revision">The revision.</param>
    /// <param name="form">The form.</param>
    public static void Apply(ItemRevision revision, RevisionFields form)
    {
        ArgumentNullException.ThrowIfNull(revision);
        ArgumentNullException.ThrowIfNull(form);
        revision.Revision = form.Revision.Or(revision.Revision)!;
        revision.ParentRevisionId = form.ParentRevisionId.Or(revision.ParentRevisionId);
        revision.EngineeringPartNumber = form.EngineeringPartNumber.Or(revision.EngineeringPartNumber);
        revision.Description = form.Description.Or(revision.Description);
        revision.EbomStructureJson = form.EbomStructureJson.HasValue ? PlmJson.Write(form.EbomStructureJson.Value) : revision.EbomStructureJson;
        revision.MbomId = form.MbomId.Or(revision.MbomId);
        revision.RoutingId = form.RoutingId.Or(revision.RoutingId);
        revision.CadDrawingPdfAndStepFileIds = form.CadDrawingPdfAndStepFileIds.HasValue
            ? PlmJson.Write(form.CadDrawingPdfAndStepFileIds.Value)
            : revision.CadDrawingPdfAndStepFileIds;
        revision.RohsAndReachCompliant = form.RohsAndReachCompliant.Or(revision.RohsAndReachCompliant) ?? false;
        revision.ConflictMineralsCompliant = form.ConflictMineralsCompliant.Or(revision.ConflictMineralsCompliant) ?? false;
        revision.TechnicalFileRef = form.TechnicalFileRef.Or(revision.TechnicalFileRef);
        revision.ChangeSummary = form.ChangeSummary.Or(revision.ChangeSummary);
        revision.EffectiveFrom = form.EffectiveFrom.Or(revision.EffectiveFrom);
    }
}
