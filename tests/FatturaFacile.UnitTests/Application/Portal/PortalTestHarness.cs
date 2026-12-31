// <copyright file="PortalTestHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Portal;

/// <summary>
/// In-memory test harness for customer portal unit tests.
/// </summary>
internal sealed class PortalTestHarness
{
    public PortalTestHarness()
    {
        Tenants.SetupGet(t => t.TenantId).Returns(() => ActiveTenantId);
        Tenants.Setup(t => t.SetTenant(It.IsAny<Guid?>())).Callback<Guid?>(id => ActiveTenantId = id);
        CrossTenantTokens = new InMemoryCrossTenantReader<PortalAccessToken>(Tokens);
        CrossTenantSettings = new InMemoryCrossTenantReader<PortalSetting>(Settings);
        TokenService = new PortalTokenService(CrossTenantTokens, Tokens, ActivityLogs, Companies, Tenants.Object, Time, UnitOfWork.Object);
        BrandingResolver = new PortalBrandingResolver(CrossTenantSettings, Companies);
    }

    public Guid? ActiveTenantId { get; set; }

    public FakeTimeProvider Time { get; } = new(new DateTimeOffset(2026, 12, 20, 12, 0, 0, TimeSpan.Zero));

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public InMemoryRepository<PortalAccessToken> Tokens { get; } = new();

    public InMemoryRepository<PortalActivityLog> ActivityLogs { get; } = new();

    public InMemoryRepository<PortalSetting> Settings { get; } = new();

    public InMemoryRepository<Tenant> Companies { get; } = new();

    public InMemoryRepository<Contact> Contacts { get; } = new();

    public InMemoryRepository<Quote> Quotes { get; } = new();

    public InMemoryRepository<QuoteItem> QuoteItems { get; } = new();

    public InMemoryRepository<SalesOrder> SalesOrders { get; } = new();

    public InMemoryRepository<SalesOrderItem> SalesOrderItems { get; } = new();

    public InMemoryRepository<Invoice> Invoices { get; } = new();

    public InMemoryRepository<InvoiceItem> InvoiceItems { get; } = new();

    public InMemoryRepository<SdiInvoiceMetadata> SdiInvoiceMetadata { get; } = new();

    public InMemoryRepository<DeliveryNote> DeliveryNotes { get; } = new();

    public InMemoryRepository<DeliveryNoteItem> DeliveryNoteItems { get; } = new();

    public InMemoryRepository<ContactAddress> ContactAddresses { get; } = new();

    public InMemoryRepository<PortalTicket> Tickets { get; } = new();

    public InMemoryRepository<PortalTicketMessage> TicketMessages { get; } = new();

    public InMemoryRepository<PortalAppointment> Appointments { get; } = new();

    public InMemoryRepository<PortalAttachment> Attachments { get; } = new();

    public InMemoryRepository<PortalServiceReport> ServiceReports { get; } = new();

    public InMemoryRepository<PortalServiceReportLine> ServiceReportLines { get; } = new();

    public InMemoryRepository<PortalPaymentLink> PaymentLinks { get; } = new();

    public InMemoryRepository<PrintDocumentTemplate> PrintTemplates { get; } = new();

    public InMemoryCrossTenantReader<PortalAccessToken> CrossTenantTokens { get; }

    public InMemoryCrossTenantReader<PortalSetting> CrossTenantSettings { get; }

    public FakePortalMailer Mailer { get; } = new();

    public FakePortalAttachmentStore AttachmentStore { get; } = new();

    public FakeGridQuery GridQuery { get; } = new();

    public PortalTokenService TokenService { get; }

    public PortalBrandingResolver BrandingResolver { get; }

    public static IPrintCompanyReader EmptyCompanyReader() => Mock.Of<IPrintCompanyReader>(reader =>
        reader.ReadAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>()) == Task.FromResult(new PrintCompanyData(
            new Dictionary<string, string>(StringComparer.Ordinal),
            new Dictionary<string, PrintImage>(StringComparer.Ordinal))));

    public Tenant SeedTenant(string name = "Acme SA", string country = "CH")
    {
        var tenant = new Tenant(name, name, country, string.Equals(country, "CH", StringComparison.Ordinal) ? "CHF" : "EUR");
        Companies.Items.Add(tenant);
        ActiveTenantId = tenant.Id;
        return tenant;
    }

    public Contact SeedContact(Guid tenantId, string? companyName = "Client Corp", string? email = "client@example.test")
    {
        var contact = new Contact(ContactTypes.Customer, "IT");
        contact.AssignTenant(tenantId);
        if (companyName is not null)
        {
            contact.SetLegalProfile(LegalTypes.Company, companyName, null, null);
        }
        else
        {
            contact.SetLegalProfile(null, null, "Mario", "Rossi");
        }

        contact.SetChannels(email, null);
        Contacts.Items.Add(contact);
        return contact;
    }

    public (string Plaintext, PortalAccessToken Entity) SeedToken(
        Contact contact,
        string tokenType = PortalAccessToken.DashboardType,
        bool isSingleUse = false,
        string? scopeType = null,
        Guid? scopeId = null,
        TimeSpan? lifetime = null)
    {
        var plaintext = Convert.ToHexStringLower(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        var hash = PortalTokenService.HashToken(plaintext);
        var expiresAt = Time.GetUtcNow().UtcDateTime.Add(lifetime ?? TimeSpan.FromDays(7));
        var entity = new PortalAccessToken(contact.Id, hash, tokenType, expiresAt, isSingleUse);
        entity.AssignTenant(contact.TenantId);
        if (scopeType is not null && scopeId is { } sid)
        {
            entity.LimitTo(scopeType, sid);
        }

        Tokens.Items.Add(entity);
        return (plaintext, entity);
    }

    internal sealed class FakeTimeProvider(DateTimeOffset initial) : TimeProvider
    {
        private DateTimeOffset _now = initial;

        public override DateTimeOffset GetUtcNow() => _now;

        public void Advance(TimeSpan delta) => _now = _now.Add(delta);
    }

    internal sealed class FakePortalMailer : IPortalMailer
    {
        public List<PortalMagicLinkMail> MagicLinks { get; } = [];

        public List<PortalOtpMail> Otps { get; } = [];

        public Task SendMagicLinkAsync(PortalMagicLinkMail mail, CancellationToken cancellationToken)
        {
            MagicLinks.Add(mail);
            return Task.CompletedTask;
        }

        public Task SendOtpAsync(PortalOtpMail mail, CancellationToken cancellationToken)
        {
            Otps.Add(mail);
            return Task.CompletedTask;
        }
    }

    internal sealed class FakePortalAttachmentStore : IPortalAttachmentStore
    {
        public Dictionary<string, byte[]> Files { get; } = [];

        public Task<byte[]?> ReadAsync(string storagePath, CancellationToken cancellationToken) =>
            Task.FromResult(Files.TryGetValue(storagePath, out var bytes) ? bytes : null);

        public Task SaveAsync(string storagePath, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
        {
            Files[storagePath] = content.ToArray();
            return Task.CompletedTask;
        }
    }

    internal sealed class FakeGridQuery : IGridQuery
    {
        public Task<GridResult<TResult>> ExecuteAsync<TSource, TResult>(
            IQueryable<TSource> source,
            GridColumnMap<TSource> columns,
            GridRequest request,
            Func<IQueryable<TSource>, IQueryable<TResult>> projection,
            CancellationToken cancellationToken = default)
        {
            var projected = projection(source).ToList();
            var page = new GridPagedResult<TResult>(projected, projected.Count, request.Page, request.PerPage);
            return Task.FromResult(GridResult.FromPage(page));
        }
    }
}
