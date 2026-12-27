// <copyright file="CollaborationRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Registers the services of collaboration.</summary>
public static class CollaborationRegistration
{
    /// <summary>Adds the services. The registration order of the record types is the order of the search results.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCollaboration(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<ICollaborationRecordSource, ContactRecordSource>()
            .AddScoped<ICollaborationRecordSource, InvoiceRecordSource>()
            .AddScoped<ICollaborationRecordSource, QuoteRecordSource>()
            .AddScoped<ICollaborationRecordSource, ProductRecordSource>()
            .AddScoped<ICollaborationRecordSource, ProjectRecordSource>()
            .AddScoped<ICollaborationRecordSource, SupplierRecordSource>()
            .AddScoped<ICollaborationRecordSource, EmployeeRecordSource>()
            .AddScoped<CollaborationRecords>()
            .AddScoped<CollaborationMembers>()
            .AddScoped<CollabCommentPresenter>()
            .AddScoped<CollaborationTags>()
            .AddScoped<ICollaborationMentionNotifier, CommunicationCollaborationMentionNotifier>();
    }
}
