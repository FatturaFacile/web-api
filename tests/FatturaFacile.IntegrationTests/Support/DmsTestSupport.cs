// <copyright file="DmsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the document manager HTTP tests: rows are written straight to the database.</summary>
public static class DmsTestSupport
{
    /// <summary>The route of the module.</summary>
    public const string Root = "/api/v1/dms";

    /// <summary>Adds a folder.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="name">The name.</param>
    /// <param name="parent">The parent folder.</param>
    /// <param name="roles">The roles allowed in the folder; none opens it to every role.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedFolderAsync(this ApiFactory factory, Guid tenantId, string name, Guid? parent = null, params string[] roles)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var folder = new DmsFolder { Name = name, ParentId = parent, AccessRolesJson = DmsJson.WriteRoles(roles) };
            folder.AssignTenant(tenantId);
            _ = db.Set<DmsFolder>().Add(folder);
            _ = await db.SaveChangesAsync();
            return folder.Id;
        });
    }

    /// <summary>Adds a document.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="title">The title.</param>
    /// <param name="confidential">Whether the document is confidential.</param>
    /// <param name="folder">The folder.</param>
    /// <param name="roles">The roles allowed to see the document; none opens it to every role.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedDocumentAsync(this ApiFactory factory, Guid tenantId, string title, bool confidential = false, Guid? folder = null, params string[] roles)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var document = new DmsDocument { Title = title, IsConfidential = confidential, FolderId = folder, AccessRolesJson = DmsJson.WriteRoles(roles) };
            document.AssignTenant(tenantId);
            _ = db.Set<DmsDocument>().Add(document);
            _ = await db.SaveChangesAsync();
            return document.Id;
        });
    }

    /// <summary>Adds an approval template with its steps.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="name">The name.</param>
    /// <param name="active">Whether the template can start a request.</param>
    /// <param name="steps">The steps: a user step names a user, a role step names a role.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedTemplateAsync(this ApiFactory factory, Guid tenantId, string name, bool active, params (string Type, Guid? User, string? Role)[] steps)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var template = new DmsApprovalTemplate { Name = name, IsActive = active };
            template.AssignTenant(tenantId);
            _ = db.Set<DmsApprovalTemplate>().Add(template);
            var position = 0;
            foreach (var (type, user, role) in steps)
            {
                position++;
                var step = new DmsApprovalTemplateStep { TemplateId = template.Id, Position = position, Name = string.Create(CultureInfo.InvariantCulture, $"Step {position}"), ApproverType = type, ApproverUserId = user, ApproverRole = role };
                step.AssignTenant(tenantId);
                _ = db.Set<DmsApprovalTemplateStep>().Add(step);
            }

            _ = await db.SaveChangesAsync();
            return template.Id;
        });
    }

    /// <summary>Adds an approval request.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="templateId">The template.</param>
    /// <param name="requestedBy">Who asked for the approval.</param>
    /// <param name="totalSteps">The number of steps.</param>
    /// <param name="status">The status.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedRequestAsync(this ApiFactory factory, Guid tenantId, Guid documentId, Guid? templateId, Guid? requestedBy, int totalSteps = 1, string status = DmsApprovalStatuses.Pending)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var request = new DmsApprovalRequest
            {
                DocumentId = documentId,
                TemplateId = templateId,
                TemplateName = "Seeded route",
                RequestedBy = requestedBy,
                TotalSteps = totalSteps,
                Status = status,
            };
            request.AssignTenant(tenantId);
            _ = db.Set<DmsApprovalRequest>().Add(request);
            _ = await db.SaveChangesAsync();
            return request.Id;
        });
    }

    /// <summary>Reads a request back.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The request.</param>
    /// <returns>The stored request.</returns>
    public static Task<DmsApprovalRequest> RequestAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<DmsApprovalRequest>().IgnoreQueryFilters().FirstAsync(r => r.Id == id));
    }

    /// <summary>Counts the live steps of a template.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="templateId">The template.</param>
    /// <returns>The number of steps.</returns>
    public static Task<int> StepCountAsync(this ApiFactory factory, Guid templateId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<DmsApprovalTemplateStep>().IgnoreQueryFilters().CountAsync(s => s.TemplateId == templateId && s.DeletedAt == null));
    }

    /// <summary>Reads the stored AI settings of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The rows.</returns>
    public static Task<IReadOnlyList<TenantAiSetting>> AiSettingsAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<TenantAiSetting>>(async db =>
            await db.Set<TenantAiSetting>().IgnoreQueryFilters().Where(s => EF.Property<Guid?>(s, "TenantId") == tenantId).ToListAsync());
    }

    /// <summary>Gets the identifiers of the rows of a list response.</summary>
    /// <param name="body">The response body.</param>
    /// <returns>The identifiers.</returns>
    public static IReadOnlyList<Guid> DmsIds(this JsonElement body) =>
        [.. body.GetProperty("data").EnumerateArray().Select(row => row.GetProperty("id").GetGuid())];
}
