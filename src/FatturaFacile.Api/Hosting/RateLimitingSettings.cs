// <copyright file="RateLimitingSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// Rate limiting settings (section "RateLimiting"): fixed one-minute windows.
/// </summary>
public sealed class RateLimitingSettings
{
    /// <summary>
    /// The configuration section name.
    /// </summary>
    public const string SectionName = "RateLimiting";

    /// <summary>
    /// The policy of the authentication endpoints.
    /// </summary>
    public const string AuthPolicy = "auth";

    /// <summary>
    /// The policy of the anonymous RFQ bidding portal.
    /// </summary>
    public const string RfqPortalPolicy = "rfq-portal";

    /// <summary>
    /// The policy of the anonymous sign-in of the supplier portal (Laravel "throttle:10,1").
    /// </summary>
    public const string SupplierPortalAuthPolicy = "supplier-portal-auth";

    /// <summary>
    /// The policy of the signed-in supplier portal (Laravel "throttle:60,1").
    /// </summary>
    public const string SupplierPortalPolicy = "supplier-portal";

    /// <summary>
    /// The policy of the anonymous SDI provider webhook.
    /// </summary>
    public const string SdiWebhookPolicy = "sdi-webhook";

    /// <summary>
    /// The policy of the anonymous Aruba webhook.
    /// </summary>
    public const string ArubaWebhookPolicy = "aruba-webhook";

    /// <summary>
    /// The policy of the anonymous lead capture addresses.
    /// </summary>
    public const string CrmLeadWebhookPolicy = "crm-lead-webhook";

    /// <summary>
    /// The policy of the anonymous Swiss eBill gateway webhook.
    /// </summary>
    public const string EbillWebhookPolicy = "ebill-webhook";

    /// <summary>
    /// The policy of the anonymous payment terminal callback.
    /// </summary>
    public const string FiscalTerminalCallbackPolicy = "fiscal-terminal-callback";

    /// <summary>
    /// The policy of the anonymous eBill hub network webhook.
    /// </summary>
    public const string EbillHubWebhookPolicy = "ebill-hub-webhook";

    /// <summary>
    /// The policy of the anonymous PagoPA receipt webhook.
    /// </summary>
    public const string PagoPaWebhookPolicy = "pagopa-webhook";

    /// <summary>
    /// The policy of the anonymous payment provider webhook.
    /// </summary>
    public const string PaymentLinkWebhookPolicy = "payment-link-webhook";

    /// <summary>The policy of the anonymous messaging provider webhooks.</summary>
    public const string OmnichannelWebhookPolicy = "omnichannel-webhook";

    /// <summary>The policy of the anonymous Teams and Slack callbacks.</summary>
    public const string CollaborationWebhookPolicy = "collaboration-webhook";

    /// <summary>The policy of the anonymous messaging document download.</summary>
    public const string OmnichannelMediaPolicy = "omnichannel-media";

    /// <summary>
    /// The policy of the anonymous e-commerce shop webhook.
    /// </summary>
    public const string EcommerceWebhookPolicy = "ecommerce-webhook";

    /// <summary>
    /// The policy of the anonymous OpenAPI.com Invoice webhook.
    /// </summary>
    public const string OpenApiInvoiceWebhookPolicy = "openapi-invoice-webhook";

    /// <summary>
    /// The policy of the signed calls of edge gateways and the MES Core.
    /// </summary>
    public const string ManufacturingMachinePolicy = "manufacturing-machine";

    /// <summary>
    /// The policy of the attendance kiosks and badge terminals, which carry the token of their site and no user.
    /// </summary>
    public const string AttendanceTerminalPolicy = "attendance-terminal";

    /// <summary>
    /// The policy of the anonymous vertical lift gateway callback.
    /// </summary>
    public const string WmsVlmCallbackPolicy = "wms-vlm-callback";

    /// <summary>
    /// The policy of the anonymous Academy certificate verification.
    /// </summary>
    public const string AcademyVerificationPolicy = "academy-verify";

    /// <summary>
    /// The policy of the anonymous waiver and size recommendation routes of the adventure parks.
    /// </summary>
    public const string ParkWaiverPolicy = "park-waiver";

    /// <summary>
    /// The policy of the anonymous enrolment form of the associations.
    /// </summary>
    public const string AssociationPublicPolicy = "association-public";

    /// <summary>
    /// The policy of the enrolment submissions of the associations.
    /// </summary>
    public const string AssociationEnrolmentPolicy = "association-enrolment";

    /// <summary>
    /// The policy of the payment callback of the associations.
    /// </summary>
    public const string AssociationPaymentPolicy = "association-payment";

    /// <summary>
    /// The policy of the anonymous carrier booking portal and gate kiosk of dock scheduling.
    /// </summary>
    public const string DockPublicPolicy = "dock-public";

    /// <summary>
    /// The policy of the anonymous satisfaction survey links.
    /// </summary>
    public const string SurveyPublicPolicy = "survey-public";

    /// <summary>
    /// The policy of the anonymous careers page of the companies.
    /// </summary>
    public const string CareersPolicy = "careers";

    /// <summary>
    /// The policy of the family portal of childcare.
    /// </summary>
    public const string ChildcareFamilyPolicy = "childcare-family";

    /// <summary>
    /// The policy of the anonymous quote signature routes of the customers.
    /// </summary>
    public const string QuoteSignaturePolicy = "quote-signature";

    /// <summary>
    /// The policy of the anonymous route that opens a payslip link (Laravel "throttle:20,1").
    /// </summary>
    public const string PayslipPortalPolicy = "payslip-portal";

    /// <summary>
    /// The policy of the anonymous shipment routes of the customs portal (Laravel "throttle:60,1").
    /// </summary>
    public const string CustomsPortalPolicy = "customs-portal";

    /// <summary>
    /// The policy of the anonymous single-use approval links (Laravel "throttle:30,1").
    /// </summary>
    public const string WorkflowRemoteApprovalPolicy = "workflow-remote-approval";

    /// <summary>
    /// The policy of the anonymous electronic signature portal (Laravel "electronic-signature-portal").
    /// </summary>
    public const string ElectronicSignaturePortalPolicy = "electronic-signature-portal";

    /// <summary>
    /// The policy of the identity check and the signature of the portal (Laravel "electronic-signature-challenge"), which guess-proofs the one-time code.
    /// </summary>
    public const string ElectronicSignatureChallengePolicy = "electronic-signature-challenge";

    /// <summary>The policy of the anonymous inbound e-mail webhook of communication (Laravel "throttle:120,1").</summary>
    public const string CommunicationInboundWebhookPolicy = "communication-inbound-webhook";

    /// <summary>
    /// The policy of the anonymous callbacks of the signature providers (Laravel "throttle:120,1").
    /// </summary>
    public const string ElectronicSignatureWebhookPolicy = "electronic-signature-webhook";

    /// <summary>
    /// The policy of the anonymous open and click tracking and unsubscribe routes of the scheduled report mails.
    /// </summary>
    public const string ReportTrackingPolicy = "report-tracking";

    /// <summary>
    /// The policy of the capture of documents with the camera of a device (Laravel "throttle:60,1").
    /// </summary>
    public const string OcrCapturePolicy = "ocr-capture";

    /// <summary>
    /// The policy of the signed download of the source file of an extraction job.
    /// </summary>
    public const string OcrSourcePolicy = "ocr-source";

    /// <summary>
    /// The policy of the anonymous inbound e-mail webhook (Laravel "throttle:120,1").
    /// </summary>
    public const string OcrInboundEmailPolicy = "ocr-inbound-email";

    /// <summary>The policy of the public dictionaries, per client address.</summary>
    public const string DictionaryPolicy = "i18n-dictionary";

    /// <summary>
    /// The policy of the sensitive system routes (backups and restores; Laravel "sensitive-system").
    /// </summary>
    public const string SensitiveSystemPolicy = "sensitive-system";

    /// <summary>
    /// The policy of the executive board pack export (Laravel "throttle:20,1").
    /// </summary>
    public const string DssExportPolicy = "dss-export";

    /// <summary>
    /// The policy of the signed report downloads (Laravel "throttle:30,1").
    /// </summary>
    public const string ReportDownloadPolicy = "report-download";

    /// <summary>
    /// The policy of the support account bootstrap (Laravel "throttle:5,1").
    /// </summary>
    public const string SupportBootstrapPolicy = "support-bootstrap";

    /// <summary>The policy of the error reports of signed-in clients (Laravel "throttle:240,1").</summary>
    public const string SiemTelemetryPolicy = "siem-telemetry";

    /// <summary>The policy of the anonymous error reports (Laravel "throttle:30,1").</summary>
    public const string SiemPublicTelemetryPolicy = "siem-telemetry-public";

    /// <summary>The policy of the anonymous load balancer probes (Laravel "throttle:health").</summary>
    public const string HealthPolicy = "health";

    /// <summary>The policy of the public status page (Laravel "throttle:60,1").</summary>
    public const string PublicStatusPolicy = "public-status";

    /// <summary>The policy of the Prometheus scrape (Laravel "throttle:120,1").</summary>
    public const string MetricsScrapePolicy = "metrics-scrape";

    /// <summary>Gets or sets the probes per minute and client address.</summary>
    public int HealthPermitsPerMinute { get; set; } = 120;

    /// <summary>Gets or sets the public status page requests per minute and client address.</summary>
    public int PublicStatusPermitsPerMinute { get; set; } = 60;

    /// <summary>Gets or sets the scrapes per minute and client address.</summary>
    public int MetricsScrapePermitsPerMinute { get; set; } = 120;

    /// <summary>Gets or sets the error reports per minute of a signed-in user.</summary>
    public int SiemTelemetryPermitsPerMinute { get; set; } = 240;

    /// <summary>Gets or sets the anonymous error reports per minute and client address.</summary>
    public int SiemPublicTelemetryPermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the requests per minute of an authenticated user or anonymous client address.
    /// </summary>
    public int PermitsPerMinute { get; set; } = 600;

    /// <summary>
    /// Gets or sets the authentication requests (login, refresh, register) per minute and client address.
    /// </summary>
    public int AuthPermitsPerMinute { get; set; } = 10;

    /// <summary>
    /// Gets or sets the RFQ bidding portal requests per minute and client address (Laravel "throttle:30,1").
    /// </summary>
    public int RfqPortalPermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the supplier sign-in requests per minute and client address.
    /// </summary>
    public int SupplierPortalAuthPermitsPerMinute { get; set; } = 10;

    /// <summary>
    /// Gets or sets the signed-in supplier requests per minute and client address.
    /// </summary>
    public int SupplierPortalPermitsPerMinute { get; set; } = 60;

    /// <summary>
    /// Gets or sets the SDI provider webhook calls per minute and client address (Laravel "throttle:120,1").
    /// </summary>
    public int SdiWebhookPermitsPerMinute { get; set; } = 120;

    /// <summary>
    /// Gets or sets the permits per minute of the Aruba webhook, per client address.
    /// </summary>
    public int ArubaWebhookPermitsPerMinute { get; set; } = 240;

    /// <summary>
    /// Gets or sets the permits per minute of a lead capture address, per client address.
    /// </summary>
    public int CrmLeadWebhookPermitsPerMinute { get; set; } = 120;

    /// <summary>
    /// Gets or sets the permits per minute a client address has on the web-to-lead addresses.
    /// </summary>
    public int CrmWebToLeadPermitsPerMinute { get; set; } = 300;

    /// <summary>
    /// Gets or sets the payment terminal callbacks a client may send per minute.
    /// </summary>
    public int FiscalTerminalCallbackPermitsPerMinute { get; set; } = 120;

    /// <summary>
    /// Gets or sets the Swiss eBill webhook calls per minute and client address (Laravel "throttle:300,1").
    /// </summary>
    public int EbillWebhookPermitsPerMinute { get; set; } = 300;

    /// <summary>
    /// Gets or sets the eBill hub network webhook calls per minute and client address (Laravel "throttle:300,1").
    /// </summary>
    public int EbillHubWebhookPermitsPerMinute { get; set; } = 300;

    /// <summary>
    /// Gets or sets the PagoPA receipt webhook calls per minute and client address (Laravel "throttle:300,1").
    /// </summary>
    public int PagoPaWebhookPermitsPerMinute { get; set; } = 300;

    /// <summary>Gets or sets the permits per minute and client of the payment provider webhook.</summary>
    public int PaymentLinkWebhookPermitsPerMinute { get; set; } = 120;

    /// <summary>Gets or sets the permits per minute and client of the inbound e-mail webhook of communication.</summary>
    public int CommunicationInboundWebhookPermitsPerMinute { get; set; } = 120;

    /// <summary>Gets or sets the permits per minute and client of the messaging provider webhooks.</summary>
    public int OmnichannelWebhookPermitsPerMinute { get; set; } = 600;

    /// <summary>Gets or sets the permits per minute and client of the Teams and Slack callbacks.</summary>
    public int CollaborationWebhookPermitsPerMinute { get; set; } = 600;

    /// <summary>Gets or sets the permits per minute and client of the messaging document download.</summary>
    public int OmnichannelMediaPermitsPerMinute { get; set; } = 120;

    /// <summary>
    /// Gets or sets the e-commerce shop webhook calls per minute and client address (Laravel "throttle:300,1").
    /// </summary>
    public int EcommerceWebhookPermitsPerMinute { get; set; } = 300;

    /// <summary>
    /// Gets or sets the OpenAPI.com Invoice webhook calls per minute and client address (Laravel "throttle:300,1").
    /// </summary>
    public int OpenApiInvoiceWebhookPermitsPerMinute { get; set; } = 300;

    /// <summary>
    /// Gets or sets the kiosk and badge terminal calls per minute and client address (Laravel "throttle:240,1").
    /// </summary>
    public int AttendanceTerminalPermitsPerMinute { get; set; } = 240;

    /// <summary>
    /// Gets or sets the vertical lift gateway callbacks per minute and client address (Laravel "throttle:600,1").
    /// </summary>
    public int WmsVlmCallbackPermitsPerMinute { get; set; } = 600;

    /// <summary>
    /// Gets or sets the certificate verifications per minute and client address (Laravel "throttle:30,1").
    /// </summary>
    public int AcademyVerificationPermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the public waiver requests of the adventure parks per minute and client address (Laravel "throttle:30,1").
    /// </summary>
    public int ParkWaiverPermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the public enrolment form requests of the associations per minute and client address.
    /// </summary>
    public int AssociationPublicPermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the enrolment submissions per minute and client address.
    /// </summary>
    public int AssociationEnrolmentPermitsPerMinute { get; set; } = 5;

    /// <summary>
    /// Gets or sets the association payment callbacks per minute and client address.
    /// </summary>
    public int AssociationPaymentPermitsPerMinute { get; set; } = 60;

    /// <summary>
    /// Gets or sets the public dock scheduling requests per minute and client address (Laravel "throttle:30,1").
    /// </summary>
    public int DockPublicPermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the public survey requests per minute and client address (Laravel "throttle:60,1").
    /// </summary>
    public int SurveyPublicPermitsPerMinute { get; set; } = 60;

    /// <summary>
    /// Gets or sets the public careers page requests per minute and client address (Laravel "throttle:60,1").
    /// </summary>
    public int CareersPermitsPerMinute { get; set; } = 60;

    /// <summary>
    /// Gets or sets the public quote signature requests per minute and client address (Laravel "throttle:30,1").
    /// </summary>
    public int QuoteSignaturePermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the payslip link requests per minute and client address (Laravel "throttle:20,1").
    /// </summary>
    public int PayslipPortalPermitsPerMinute { get; set; } = 20;

    /// <summary>
    /// Gets or sets the customs portal requests per minute and client address (Laravel "throttle:60,1").
    /// </summary>
    public int CustomsPortalPermitsPerMinute { get; set; } = 60;

    /// <summary>
    /// Gets or sets the childcare family portal requests per minute and client address (Laravel "throttle:60,1").
    /// </summary>
    public int ChildcareFamilyPermitsPerMinute { get; set; } = 60;

    /// <summary>
    /// Gets or sets the approval link requests per minute and client address (Laravel "throttle:30,1").
    /// </summary>
    public int WorkflowRemoteApprovalPermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the electronic signature portal requests per minute and client address (Laravel "throttle:electronic-signature-portal").
    /// </summary>
    public int ElectronicSignaturePortalPermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the identity check and signature requests of the electronic signature portal per minute and client address.
    /// </summary>
    public int ElectronicSignatureChallengePermitsPerMinute { get; set; } = 5;

    /// <summary>
    /// Gets or sets the provider callbacks of the electronic signature module per minute and client address.
    /// </summary>
    public int ElectronicSignatureWebhookPermitsPerMinute { get; set; } = 120;

    /// <summary>
    /// Gets or sets the scheduled report tracking requests per minute and client address (Laravel "throttle:120,1").
    /// </summary>
    public int ReportTrackingPermitsPerMinute { get; set; } = 120;

    /// <summary>
    /// Gets or sets the permits per minute of the capture of documents.
    /// </summary>
    public int OcrCapturePermitsPerMinute { get; set; } = 60;

    /// <summary>
    /// Gets or sets the permits per minute of the signed download of source files.
    /// </summary>
    public int OcrSourcePermitsPerMinute { get; set; } = 120;

    /// <summary>
    /// Gets or sets the permits per minute of the inbound e-mail webhook.
    /// </summary>
    public int OcrInboundEmailPermitsPerMinute { get; set; } = 120;

    /// <summary>Gets or sets the dictionary requests a client address may make per minute.</summary>
    public int DictionaryPermitsPerMinute { get; set; } = 240;

    /// <summary>
    /// Gets or sets the sensitive system requests per minute and user (Laravel "sensitive-system").
    /// </summary>
    public int SensitiveSystemPermitsPerMinute { get; set; } = 10;

    /// <summary>
    /// Gets or sets the board pack exports per minute and user (Laravel "throttle:20,1").
    /// </summary>
    public int DssExportPermitsPerMinute { get; set; } = 20;

    /// <summary>
    /// Gets or sets the signed report downloads per minute and client address (Laravel "throttle:30,1").
    /// </summary>
    public int ReportDownloadPermitsPerMinute { get; set; } = 30;

    /// <summary>
    /// Gets or sets the support account bootstrap requests per minute and client address (Laravel "throttle:5,1").
    /// </summary>
    public int SupportBootstrapPermitsPerMinute { get; set; } = 5;

    /// <summary>
    /// Gets or sets the signed manufacturing calls accepted per minute and address.
    /// </summary>
    public int ManufacturingMachinePermitsPerMinute { get; set; } = 600;
}
