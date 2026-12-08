// <copyright file="TenantConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Tenant"/> to "tenants"; the status is stored lower-case as in Laravel ("active", "suspended").
/// </summary>
public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenants");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(t => t.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(t => t.LegalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(t => t.FiscalCode).HasMaxLength(32);
        _ = builder.Property(t => t.VatNumber).HasMaxLength(32);
        _ = builder.Property(t => t.UidNumber).HasMaxLength(32);
        _ = builder.Property(t => t.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(t => t.DefaultCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(t => t.Status)
            .HasMaxLength(20)
            .HasConversion(status => status.ToString().ToLowerInvariant(), value => Enum.Parse<TenantStatus>(value, ignoreCase: true));
        _ = builder.Property(t => t.IsMaintenance);
        _ = builder.Property(t => t.PlanCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(t => t.SdiChannel).HasMaxLength(30);
        _ = builder.Property(t => t.SdiPecSmtpHost).HasMaxLength(255);
        _ = builder.Property(t => t.SdiPecSmtpPort);
        _ = builder.Property(t => t.SdiPecImapHost).HasMaxLength(255);
        _ = builder.Property(t => t.SdiPecImapPort);
        _ = builder.Property(t => t.SdiPecUsername).HasMaxLength(255);
        _ = builder.Property(t => t.SdiPecPassword);
        _ = builder.Property(t => t.SdiPecAddress).HasMaxLength(255);
        _ = builder.Property(t => t.SdiPecFirstSentAt);
        _ = builder.Property(t => t.SdiFileCounter);
        _ = builder.Property(t => t.SdiEnvironment).HasMaxLength(20).IsRequired().HasDefaultValue(SdiEnvironments.Production);
        _ = builder.Property(t => t.SdiApiCredentials);
        _ = builder.Property(t => t.SdiWebhookSecret);
        _ = builder.Property(t => t.SdiSignOutgoing);
        _ = builder.Property(t => t.SdiLastPollAt);
        _ = builder.Property(t => t.AdeTelematicAddressRegistered);
        _ = builder.Property(t => t.AdeConservationAgreementAt);
        _ = builder.Property(t => t.Iban).HasMaxLength(Tenant.IbanMaxLength);
        _ = builder.Property(t => t.QrIban).HasMaxLength(Tenant.IbanMaxLength);
        _ = builder.Property(t => t.QrrPrefix).HasMaxLength(6);
        _ = builder.Property(t => t.DefaultReferenceType).HasMaxLength(4).IsRequired().HasDefaultValue(QrReferenceTypes.Qrr);
        _ = builder.Property(t => t.QrBillPerforation).HasMaxLength(30).IsRequired().HasDefaultValue(QrBillPerforations.DashedLineWithScissors);
        _ = builder.Property(t => t.SdiCode).HasMaxLength(Tenant.SdiCodeLength);
        _ = builder.Property(t => t.PecEmail).HasMaxLength(255);
        _ = builder.Property(t => t.CustomsApprovedExporterNumber).HasMaxLength(Tenant.ExporterNumberMaxLength);
        _ = builder.Property(t => t.RexExporterNumber).HasMaxLength(Tenant.ExporterNumberMaxLength);
        _ = builder.Property(t => t.EoriNumber).HasMaxLength(Tenant.EoriMaxLength);
        _ = builder.Property(t => t.DocumentQuotaPoints).HasPrecision(10, 1);
        _ = builder.Property(t => t.MaxUsers);
        _ = builder.Property(t => t.MaxCustomRoles);
        _ = builder.Property(t => t.Settings)
            .HasConversion(JsonColumnConversions.JsonMapConverter, JsonColumnConversions.JsonMapComparer);
        _ = builder.Ignore(t => t.IsAccessible);

        _ = builder.HasIndex(t => t.Country);
        _ = builder.HasIndex(t => t.Status);
        _ = builder.HasIndex(t => t.FiscalCode);
        _ = builder.HasIndex(t => t.VatNumber);
        _ = builder.HasIndex(t => t.UidNumber);
    }
}
