import os

root = r"C:/Users/david/source/repos/FatturaFacile.Api/FatturaFacile.Infrastructure/Persistence/Configurations"

HEADER = """// <copyright file="{name}Configuration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="{name}"/> to "{table}". The tenant{extra_doc} cascade on delete, as in Laravel.
/// </summary>
public sealed class {name}Configuration : IEntityTypeConfiguration<{name}>
{{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<{name}> builder)
    {{
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("{table}");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
{body}
    }}
}}
"""

specs = [
    ("CustomerCreditProfile", "customer_credit_profiles", True, """        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.CreditLimit).HasPrecision(18, 2);
        _ = builder.Property(e => e.UsedCredit).HasPrecision(18, 2);
        _ = builder.Property(e => e.PendingOrdersAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalExposure).HasPrecision(18, 2);
        _ = builder.Property(e => e.OverdueAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.OverdueInvoicesCount);
        _ = builder.Property(e => e.MaxOverdueDays);
        _ = builder.Property(e => e.CreditStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RiskRating).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IsCreditHold);
        _ = builder.Property(e => e.HoldReason);
        _ = builder.Property(e => e.LastEvaluatedAt);
        _ = builder.Property(e => e.EvaluatedBy);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });"""),
    ("CreditLimit", "customer_credit_limits", True, """        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.GrantedLimit).HasPrecision(18, 2);
        _ = builder.Property(e => e.InsuredLimit).HasPrecision(18, 2);
        _ = builder.Property(e => e.InsurerName).HasMaxLength(CreditLimit.InsurerNameMaxLength);
        _ = builder.Property(e => e.PolicyNumber).HasMaxLength(CreditLimit.PolicyNumberMaxLength);
        _ = builder.Property(e => e.CoveragePercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.MaxOverdueDays);
        _ = builder.Property(e => e.OverdueToleranceAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ReactionPolicy).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.ValidFrom });"""),
    ("CustomerCreditOverride", "customer_credit_overrides", True, """        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.Scope).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Reason).IsRequired();
        _ = builder.Property(e => e.AuthorizedBy);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.Property(e => e.RevokedBy);
        _ = builder.Property(e => e.RevokeReason);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });"""),
    ("SalesOrderHold", "sales_order_holds", False, """        _ = builder.Property(e => e.SalesOrderId).IsRequired();
        _ = builder.Property(e => e.HoldType).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.HoldReason).IsRequired();
        _ = builder.Property(e => e.PlacedBy);
        _ = builder.Property(e => e.PlacedAt);
        _ = builder.Property(e => e.ReleasedBy);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.Property(e => e.ReleaseNotes);
        _ = builder.Ignore(e => e.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesOrder>().WithMany().HasForeignKey(e => e.SalesOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => e.SalesOrderId);"""),
    ("CustomerLedgerEntry", "customer_ledger_entries", True, """        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.EntryNumber).IsRequired();
        _ = builder.Property(e => e.EntryDate);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.EntryType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DocumentReference);
        _ = builder.Property(e => e.DebitAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.BalanceAfter).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ClearedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ClearedAt);
        _ = builder.Property(e => e.GlJournalEntryId);
        _ = builder.Property(e => e.Notes);
        _ = builder.Ignore(e => e.OutstandingAmount);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.EntryDate });
        _ = builder.HasIndex(e => e.EntryNumber);"""),
    ("ReceivableOpenItem", "receivable_items", True, """        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DocumentNumber);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.OriginalAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.OpenAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.IssueDate);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.ValueDate);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DisputeReason).HasMaxLength(ReceivableOpenItem.DisputeReasonMaxLength);
        _ = builder.Property(e => e.DisputedAt);
        _ = builder.Ignore(e => e.IsOpen);
        _ = builder.Ignore(e => e.IsWrittenOff);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.Status });
        _ = builder.HasIndex(e => new { e.InvoiceId, e.Sequence });"""),
    ("ReceivableSettlement", "receivable_allocations", False, """        _ = builder.Property(e => e.ReceivableItemId).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Origin).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.SourceReference).HasMaxLength(ReceivableSettlement.ReferenceMaxLength);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ValueDate);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.AllocatedBy);
        _ = builder.Property(e => e.ReversedAt);
        _ = builder.Property(e => e.ReversedBy);
        _ = builder.Ignore(e => e.IsReversed);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ReceivableOpenItem>().WithMany().HasForeignKey(e => e.ReceivableItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.ReceivableItemId);
        _ = builder.HasIndex(e => new { e.SourceType, e.SourceId });"""),
    ("CustomerStatementDispatch", "customer_statement_dispatches", True, """        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.Recipient).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Error);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.SentAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);"""),
    ("ReceivableProvisionPosting", "receivable_provision_postings", False, """        _ = builder.Property(e => e.AsOf);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TotalProvision).HasPrecision(18, 2);
        _ = builder.Property(e => e.PreviousProvision).HasPrecision(18, 2);
        _ = builder.Property(e => e.AdjustmentAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.Breakdown);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AsOf });"""),
    ("ReceivableProvisionRate", "receivable_provision_rates", False, """        _ = builder.Property(e => e.BucketKey).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RatePercent).HasPrecision(5, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.BucketKey });"""),
]

for name, table, with_contact, body in specs:
    extra = " and the customer" if with_contact else ""
    text = HEADER.format(name=name, table=table, extra_doc=extra, body=body)
    # the "tenant and the customer cascade" wording
    text = text.replace("The tenant" + extra + " cascade on delete", "The tenant" + extra + (" cascade" if with_contact else " cascades") + " on delete")
    if "Contact>" not in body:
        text = text.replace("using FatturaFacile.Domain.Crm;" + chr(10), "")
    path = os.path.join(root, name + "Configuration.cs")
    with open(path, "w", encoding="utf-8", newline="\n") as handle:
        handle.write(text)
    print(path)
