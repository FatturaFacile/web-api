// <copyright file="HrInterviewNoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="InterviewNote"/> to the hr_interview_notes table.</summary>
public sealed class HrInterviewNoteConfiguration : IEntityTypeConfiguration<InterviewNote>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InterviewNote> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_interview_notes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.JobApplicationId);
        _ = builder.Property(e => e.InterviewerId);
        _ = builder.Property(e => e.InterviewedAt);
        _ = builder.Property(e => e.Rating);
        _ = builder.Property(e => e.Note).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.JobApplicationId });
    }
}
