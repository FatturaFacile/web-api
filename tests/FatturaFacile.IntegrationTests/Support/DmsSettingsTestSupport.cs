// <copyright file="DmsSettingsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and reads the tags, retention policies, storage settings and preservation chain of the document manager.</summary>
public static class DmsSettingsTestSupport
{
    /// <summary>Adds a tag.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="name">The name.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedTagAsync(this ApiFactory factory, Guid tenantId, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var tag = new DmsTag { Name = name };
            tag.AssignTenant(tenantId);
            _ = db.Set<DmsTag>().Add(tag);
            _ = await db.SaveChangesAsync();
            return tag.Id;
        });
    }

    /// <summary>Puts a tag on a document.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="tagId">The tag.</param>
    /// <returns>A task.</returns>
    public static Task TagDocumentAsync(this ApiFactory factory, Guid tenantId, Guid documentId, Guid tagId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = new DmsDocumentTag { DocumentId = documentId, TagId = tagId };
            row.AssignTenant(tenantId);
            _ = db.Set<DmsDocumentTag>().Add(row);
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Adds a document the search can find.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="title">The title.</param>
    /// <param name="description">The description.</param>
    /// <param name="ocrText">The text read from the file.</param>
    /// <param name="confidential">Whether the document is confidential.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedSearchableAsync(this ApiFactory factory, Guid tenantId, string title, string? description = null, string? ocrText = null, bool confidential = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var document = new DmsDocument { Title = title, SearchText = title.ToLowerInvariant(), Description = description, OcrText = ocrText, IsConfidential = confidential };
            document.AssignTenant(tenantId);
            _ = db.Set<DmsDocument>().Add(document);
            _ = await db.SaveChangesAsync();
            return document.Id;
        });
    }

    /// <summary>Adds a retention policy.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="name">The name.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedPolicyAsync(this ApiFactory factory, Guid tenantId, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var policy = new DmsRetentionPolicy { Name = name, RetentionMonths = 12 };
            policy.AssignTenant(tenantId);
            _ = db.Set<DmsRetentionPolicy>().Add(policy);
            _ = await db.SaveChangesAsync();
            return policy.Id;
        });
    }

    /// <summary>Points a document at a retention policy.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="policyId">The policy.</param>
    /// <returns>A task.</returns>
    public static Task SetPolicyAsync(this ApiFactory factory, Guid documentId, Guid policyId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var document = await db.Set<DmsDocument>().IgnoreQueryFilters().SingleAsync(d => d.Id == documentId);
            document.RetentionPolicyId = policyId;
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Reads the retention policy of a document.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="documentId">The document.</param>
    /// <returns>The policy, if any.</returns>
    public static Task<Guid?> PolicyOfAsync(this ApiFactory factory, Guid documentId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
            (await db.Set<DmsDocument>().IgnoreQueryFilters().SingleAsync(d => d.Id == documentId)).RetentionPolicyId);
    }

    /// <summary>Changes a field of the stored chain link at a position, as a forger would.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="sequence">The position.</param>
    /// <param name="change">What to change.</param>
    /// <returns>A task.</returns>
    public static Task TamperAsync(this ApiFactory factory, Guid tenantId, int sequence, Action<DmsPreservationChainLink> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(change);
        return factory.InGlobalScopeAsync(async db =>
        {
            var link = await db.Set<DmsPreservationChainLink>().IgnoreQueryFilters()
                .SingleAsync(l => EF.Property<Guid?>(l, "TenantId") == tenantId && l.Sequence == sequence);
            change(link);
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Adds a link to the chain as it is, without any check.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="sequence">The position.</param>
    /// <param name="previousHash">The hash of the link before.</param>
    /// <returns>The hash of the new link.</returns>
    public static Task<string> SeedLinkAsync(this ApiFactory factory, Guid tenantId, int sequence, string previousHash)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var package = Guid.NewGuid();
            var link = new DmsPreservationChainLink
            {
                Sequence = sequence,
                PackageId = package,
                PackageHash = "abc",
                PreviousLinkHash = previousHash,
                LinkHash = DmsPreservationChain.ComputeHash(sequence, package, "abc", previousHash),
            };
            link.AssignTenant(tenantId);
            _ = db.Set<DmsPreservationChainLink>().Add(link);
            _ = await db.SaveChangesAsync();
            return link.LinkHash;
        });
    }
}
