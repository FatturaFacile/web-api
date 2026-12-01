<?php

declare(strict_types=1);

use App\Http\Controllers\Api\LookupController;
use App\Http\Controllers\Api\TranslationController;
use App\Http\Controllers\Api\V1\Accounting\GeneralLedgerController;
use App\Http\Controllers\Api\V1\Accounting\VendorAgingController;
use App\Http\Controllers\Api\V1\AccountingController;
use App\Http\Controllers\Api\V1\Admin\TenantAccessRequestController;
use App\Http\Controllers\Api\V1\Admin\TenantPlanController;
use App\Http\Controllers\Api\V1\Admin\UserTenantAccessController;
use App\Http\Controllers\Api\V1\AlertController;
use App\Http\Controllers\Api\V1\AppointmentController;
use App\Http\Controllers\Api\V1\AttachmentController;
use App\Http\Controllers\Api\V1\Audit\AuditLedgerController;
use App\Http\Controllers\Api\V1\Audit\AuditLedgerExportController;
use App\Http\Controllers\Api\V1\AuthController;
use App\Http\Controllers\Api\V1\AutomotiveController;
use App\Http\Controllers\Api\V1\Banking\BankReconciliationRuleController;
use App\Http\Controllers\Api\V1\Banking\BankStatementController;
use App\Http\Controllers\Api\V1\Banking\Iso20022Controller;
use App\Http\Controllers\Api\V1\Banking\Iso20022HubController;
use App\Http\Controllers\Api\V1\ConstructionController;
use App\Http\Controllers\Api\V1\ContactFiscalController;
use App\Http\Controllers\Api\V1\ContactInsightsController;
use App\Http\Controllers\Api\V1\ContactRegistryController;
use App\Http\Controllers\Api\V1\Cpq\PublicQuoteSignatureController;
use App\Http\Controllers\Api\V1\Cpq\QuoteApprovalTierController;
use App\Http\Controllers\Api\V1\Cpq\QuoteCpqController;
use App\Http\Controllers\Api\V1\CrmController;
use App\Http\Controllers\Api\V1\CustomsTaricCodeController;
use App\Http\Controllers\Api\V1\Dashboard\DashboardBuilderController;
use App\Http\Controllers\Api\V1\DashboardController;
use App\Http\Controllers\Api\V1\DeliveryNoteController;
use App\Http\Controllers\Api\V1\DocumentEmailController;
use App\Http\Controllers\Api\V1\DocumentPdfController;
use App\Http\Controllers\Api\V1\DocumentQuotaController;
use App\Http\Controllers\Api\V1\DocumentTemplateController;
use App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController;
use App\Http\Controllers\Api\V1\Ecommerce\EcommerceWebhookController;
use App\Http\Controllers\Api\V1\ExpenseController;
use App\Http\Controllers\Api\V1\FieldServiceController;
use App\Http\Controllers\Api\V1\FleetRentalController;
use App\Http\Controllers\Api\V1\ForeignTradeController;
use App\Http\Controllers\Api\V1\FreeTradeAgreementController;
use App\Http\Controllers\Api\V1\HealthController;
use App\Http\Controllers\Api\V1\HrController;
use App\Http\Controllers\Api\V1\IncomingInvoiceWebhookController;
use App\Http\Controllers\Api\V1\Inventory\ProductBarcodeController;
use App\Http\Controllers\Api\V1\Inventory\ProductLabelController;
use App\Http\Controllers\Api\V1\Inventory\ProductVariantController;
use App\Http\Controllers\Api\V1\InventoryController;
use App\Http\Controllers\Api\V1\InvitationAcceptanceController;
use App\Http\Controllers\Api\V1\InvoiceController;
use App\Http\Controllers\Api\V1\InvoiceCustomsOriginController;
use App\Http\Controllers\Api\V1\InvoicePaymentController;
use App\Http\Controllers\Api\V1\InvoiceQrBillController;
use App\Http\Controllers\Api\V1\InvoiceSdiController;
use App\Http\Controllers\Api\V1\LoyaltyCardController;
use App\Http\Controllers\Api\V1\Mobile\MobileApprovalController;
use App\Http\Controllers\Api\V1\Mobile\MobileAuthController;
use App\Http\Controllers\Api\V1\Mobile\MobileBootstrapController;
use App\Http\Controllers\Api\V1\Mobile\MobileDeviceController;
use App\Http\Controllers\Api\V1\Mobile\MobilePayslipController;
use App\Http\Controllers\Api\V1\Mobile\MobileReceiptController;
use App\Http\Controllers\Api\V1\Mobile\MobileSyncController;
use App\Http\Controllers\Api\V1\Mobile\MobileTenantController;
use App\Http\Controllers\Api\V1\Mobile\MobileWorkforceController;
use App\Http\Controllers\Api\V1\PasswordChangeController;
use App\Http\Controllers\Api\V1\PasswordPolicyController;
use App\Http\Controllers\Api\V1\PasswordResetController;
use App\Http\Controllers\Api\V1\PaymentImportController;
use App\Http\Controllers\Api\V1\PaymentReminderController;
use App\Http\Controllers\Api\V1\PaymentTermController;
use App\Http\Controllers\Api\V1\PortalSettingController;
use App\Http\Controllers\Api\V1\PosSaleController;
use App\Http\Controllers\Api\V1\PosSessionController;
use App\Http\Controllers\Api\V1\PosTerminalController;
use App\Http\Controllers\Api\V1\PriceListController;
use App\Http\Controllers\Api\V1\PrivacyComplianceController;
use App\Http\Controllers\Api\V1\Procurement\PublicRfqPortalController;
use App\Http\Controllers\Api\V1\ProductBrandController;
use App\Http\Controllers\Api\V1\ProductCategoryController;
use App\Http\Controllers\Api\V1\ProfessionalsController;
use App\Http\Controllers\Api\V1\PurchaseOrderController;
use App\Http\Controllers\Api\V1\PurchasesController;
use App\Http\Controllers\Api\V1\QuoteController;
use App\Http\Controllers\Api\V1\QuoteRevisionController;
use App\Http\Controllers\Api\V1\RecurringContracts\PriceIndexRateController;
use App\Http\Controllers\Api\V1\RecurringContracts\RecurringBillingRunController;
use App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController;
use App\Http\Controllers\Api\V1\RegistrationController;
use App\Http\Controllers\Api\V1\Reports\DailySummaryReportController;
use App\Http\Controllers\Api\V1\Reports\EmailBlacklistController;
use App\Http\Controllers\Api\V1\Reports\NotificationPreferenceController;
use App\Http\Controllers\Api\V1\Reports\ReportTrackingController;
use App\Http\Controllers\Api\V1\Reports\TenantReportSettingController;
use App\Http\Controllers\Api\V1\SalesKpiController;
use App\Http\Controllers\Api\V1\SalesOrderController;
use App\Http\Controllers\Api\V1\SalesOrderFulfillmentController;
use App\Http\Controllers\Api\V1\SalesOrderLineController;
use App\Http\Controllers\Api\V1\SalesPricingController;
use App\Http\Controllers\Api\V1\SalesReturnController;
use App\Http\Controllers\Api\V1\SdiWebhookController;
use App\Http\Controllers\Api\V1\ServiceReportController;
use App\Http\Controllers\Api\V1\SessionController;
use App\Http\Controllers\Api\V1\Settings\AccessDelegationController;
use App\Http\Controllers\Api\V1\Settings\AccessOverviewController;
use App\Http\Controllers\Api\V1\Settings\AccessRoleController;
use App\Http\Controllers\Api\V1\Settings\AccessTeamController;
use App\Http\Controllers\Api\V1\Settings\InvitationController;
use App\Http\Controllers\Api\V1\Settings\MemberLifecycleController;
use App\Http\Controllers\Api\V1\Settings\MemberUnlockController;
use App\Http\Controllers\Api\V1\Settings\TenantMemberController;
use App\Http\Controllers\Api\V1\SettingsController;
use App\Http\Controllers\Api\V1\StockController;
use App\Http\Controllers\Api\V1\SubscriptionController;
use App\Http\Controllers\Api\V1\SupplierCostRuleController;
use App\Http\Controllers\Api\V1\SupplierInvoiceController;
use App\Http\Controllers\Api\V1\SwissQrBillController;
use App\Http\Controllers\Api\V1\System\BootstrapSupportUserController;
use App\Http\Controllers\Api\V1\System\TenantBackupController;
use App\Http\Controllers\Api\V1\Tax\EnasarcoStatusController;
use App\Http\Controllers\Api\V1\Tax\FiscalPreviewController;
use App\Http\Controllers\Api\V1\Tax\StampDutyReportController;
use App\Http\Controllers\Api\V1\Tax\WithholdingReportController;
use App\Http\Controllers\Api\V1\TenantBrandingController;
use App\Http\Controllers\Api\V1\TenantPreferencesController;
use App\Http\Controllers\Api\V1\TimeAttendanceController;
use App\Http\Controllers\Api\V1\TreasuryController;
use App\Http\Controllers\Api\V1\TwoFactorController;
use App\Http\Controllers\Api\V1\UnitOfMeasureController;
use App\Http\Controllers\Api\V1\UserPreferencesController;
use App\Http\Controllers\Api\V1\ViesValidationController;
use App\Http\Controllers\Api\V1\WorkOrderController;
use App\Http\Controllers\Portal\CustomerPortalController;
use App\Http\Controllers\Portal\PortalAuthController;
use App\Http\Controllers\Portal\PortalBrandingController;
use App\Http\Controllers\Portal\PortalCheckoutController;
use App\Http\Controllers\Portal\PortalDashboardController;
use App\Http\Controllers\Portal\PortalDocumentController;
use App\Http\Controllers\Portal\PortalSupportController;
use Illuminate\Support\Facades\Route;

Route::prefix('v1')->group(function (): void {

    // Readiness probe for load balancers and orchestrators (liveness is Laravel's /up): 200 when every check passes, 503 otherwise.
    Route::get('/health/ready', [HealthController::class, 'ready'])->middleware('throttle:health')->name('health.ready');

    // ----------------------------------------------------
    // Public Auth & Bootstrap Routes
    // ----------------------------------------------------
    Route::post('/auth/login', [AuthController::class, 'login'])->middleware(['locale', 'audit.login.throttle', 'throttle:login'])->name('auth.login');
    Route::post('/auth/two-factor-challenge', [AuthController::class, 'twoFactorChallenge'])->middleware(['locale', 'throttle:two-factor-challenge'])->name('auth.two-factor-challenge');
    Route::middleware('locale')->prefix('auth')->name('auth.')->group(function (): void {
        Route::post('/register', [RegistrationController::class, 'register'])->middleware('throttle:registration')->name('register');
        Route::get('/verify-email', [RegistrationController::class, 'verify'])->middleware('throttle:email-verification')->name('verify-email');
        Route::post('/resend-verification-email', [RegistrationController::class, 'resend'])->middleware('throttle:verification-resend')->name('resend-verification-email');
        Route::post('/forgot-password', [PasswordResetController::class, 'forgot'])->middleware('throttle:password-reset-request')->name('forgot-password');
        Route::post('/resend-reset-password-email', [PasswordResetController::class, 'resend'])->middleware('throttle:password-reset-request')->name('resend-reset-password-email');
        Route::get('/validate-reset-token', [PasswordResetController::class, 'validateToken'])->middleware('throttle:password-reset-attempt')->name('validate-reset-token');
        Route::post('/reset-password', [PasswordResetController::class, 'reset'])->middleware('throttle:password-reset-attempt')->name('reset-password');
        Route::get('/password-policy/rules', [PasswordPolicyController::class, 'rules'])->middleware('throttle:60,1')->name('password-policy.rules');
        Route::post('/password-policy/check', [PasswordPolicyController::class, 'check'])->middleware('throttle:30,1')->name('password-policy.check');
        // The token of the e-mail is the credential: whoever already has an account accepts while signed in with it.
        Route::get('/invitations/{token}', [InvitationAcceptanceController::class, 'show'])->middleware('throttle:invitation')->name('invitations.show');
        Route::post('/invitations/{token}/accept', [InvitationAcceptanceController::class, 'accept'])->middleware('throttle:invitation')->name('invitations.accept');
    });

    // Platform administrators work across tenants, so these routes have no tenant context.
    Route::middleware(['auth:sanctum', 'platform.admin', 'locale'])->prefix('admin')->name('admin.')->group(function (): void {
        Route::get('/tenant-access-requests', [TenantAccessRequestController::class, 'index'])->name('tenant-access-requests.index');
        Route::post('/tenant-access-requests/{id}/approve', [TenantAccessRequestController::class, 'approve'])->name('tenant-access-requests.approve');
        Route::post('/tenant-access-requests/{id}/move', [TenantAccessRequestController::class, 'move'])->name('tenant-access-requests.move');
        Route::put('/tenants/{id}/document-quota', [DocumentQuotaController::class, 'update'])->name('tenants.document-quota');
        Route::put('/tenants/{id}/plan', [TenantPlanController::class, 'update'])->whereUuid('id')->name('tenants.plan');
        Route::post('/tenant-access-requests/{id}/reject', [TenantAccessRequestController::class, 'reject'])->name('tenant-access-requests.reject');
        Route::get('/access-options', [UserTenantAccessController::class, 'options'])->name('access-options');
        Route::get('/users', [UserTenantAccessController::class, 'users'])->name('users.index');
        Route::get('/tenants', [UserTenantAccessController::class, 'tenants'])->name('tenants.index');
        Route::get('/users/{userId}/tenants', [UserTenantAccessController::class, 'userTenants'])->whereUuid('userId')->name('users.tenants.index');
        Route::put('/users/{userId}/tenants/{tenantId}', [UserTenantAccessController::class, 'saveUserTenant'])->whereUuid(['userId', 'tenantId'])->name('users.tenants.update');
        Route::delete('/users/{userId}/tenants/{tenantId}', [UserTenantAccessController::class, 'removeUserTenant'])->whereUuid(['userId', 'tenantId'])->name('users.tenants.destroy');
    });

    // Mobile companion: OAuth2 authorization-code + PKCE (S256) on top of the regular login pipeline
    Route::prefix('mobile/auth/pkce')->name('mobile.auth.pkce.')->middleware(['locale', 'throttle:login'])->group(function (): void {
        Route::post('/authorize', [MobileAuthController::class, 'authorizeRequest'])->name('authorize');
        Route::post('/token', [MobileAuthController::class, 'token'])->name('token');
    });

    Route::get('/system/bootstrap-support', BootstrapSupportUserController::class)
        ->middleware('throttle:5,1')
        ->name('system.bootstrap-support');

    Route::get('/translations/{locale}', [TranslationController::class, 'index'])->name('translations.index');
    Route::get('/lookups/{category_code}', [LookupController::class, 'getByCategory'])->name('lookups.getByCategory');

    // ----------------------------------------------------
    // SDI provider webhook (authenticated by shared secret)
    // ----------------------------------------------------
    Route::post('/webhooks/sdi', SdiWebhookController::class)->middleware('throttle:120,1')->name('webhooks.sdi');
    Route::post('/webhooks/sdi/incoming-invoice', IncomingInvoiceWebhookController::class)->middleware('throttle:120,1')->name('webhooks.sdi.incoming-invoice');
    Route::post('/webhooks/ecommerce/{channelUuid}', EcommerceWebhookController::class)->middleware('throttle:300,1')->name('webhooks.ecommerce');

    // ----------------------------------------------------
    // Module 09: Customer Portal Magic Link API (Public Token-Authenticated)
    // ----------------------------------------------------
    Route::prefix('portal')->name('portal.')->middleware('throttle:60,1')->group(function (): void {
        Route::get('/access/{token}', [CustomerPortalController::class, 'access'])->name('access');
        // Magic-link tokens are 64 hex characters; the session API below shares these paths with UUID ids.
        Route::get('/quotes/{token}', [CustomerPortalController::class, 'showQuote'])->where('token', '[0-9a-f]{64}')->name('quotes.show');
        Route::post('/quotes/{token}/approve', [CustomerPortalController::class, 'approveQuote'])->where('token', '[0-9a-f]{64}')->name('quotes.approve');
        Route::post('/quotes/{token}/reject', [CustomerPortalController::class, 'rejectQuote'])->where('token', '[0-9a-f]{64}')->name('quotes.reject');
        Route::get('/quotes/{token}/pdf', [CustomerPortalController::class, 'downloadQuotePdf'])->where('token', '[0-9a-f]{64}')->name('quotes.pdf');
        Route::get('/invoices/{token}', [CustomerPortalController::class, 'listInvoices'])->where('token', '[0-9a-f]{64}')->name('invoices.list');
        Route::get('/invoices/{token}/{id}/pdf', [CustomerPortalController::class, 'downloadInvoicePdf'])->name('invoices.pdf');
        Route::get('/service-reports/{token}', [CustomerPortalController::class, 'listServiceReports'])->name('service-reports.list');
        Route::get('/service-reports/{token}/{id}/pdf', [CustomerPortalController::class, 'downloadServiceReportPdf'])->name('service-reports.pdf');
        Route::get('/tickets/{token}', [CustomerPortalController::class, 'listTickets'])->name('tickets.list');
        Route::post('/tickets/{token}/reply/{ticketId}', [CustomerPortalController::class, 'replyTicket'])->name('tickets.reply');
        Route::get('/appointments/{token}', [CustomerPortalController::class, 'listAppointments'])->name('appointments.list');
        Route::get('/attachments/{token}/{attachment}', [CustomerPortalController::class, 'downloadAttachment'])->name('attachments.download');

        // Self-service portal: white-label branding, passwordless sign-in and the session API of one customer.
        Route::get('/branding', PortalBrandingController::class)->name('branding');
        Route::post('/auth/request-link', [PortalAuthController::class, 'requestLink'])->middleware('throttle:5,1,portal-request-link')->name('auth.request-link');
        Route::post('/auth/verify', [PortalAuthController::class, 'verify'])->middleware('throttle:10,1,portal-verify')->name('auth.verify');

        Route::middleware('portal.session')->group(function (): void {
            Route::post('/auth/logout', [PortalAuthController::class, 'logout'])->name('auth.logout');
            Route::get('/me', PortalDashboardController::class)->name('me');
            Route::get('/quotes', [PortalDocumentController::class, 'quotes'])->name('session.quotes.index');
            Route::get('/quotes/{id}', [PortalDocumentController::class, 'showQuote'])->whereUuid('id')->name('session.quotes.show');
            Route::post('/quotes/{id}/approve', [PortalDocumentController::class, 'approveQuote'])->whereUuid('id')->name('session.quotes.approve');
            Route::post('/quotes/{id}/reject', [PortalDocumentController::class, 'rejectQuote'])->whereUuid('id')->name('session.quotes.reject');
            Route::get('/quotes/{id}/pdf', [PortalDocumentController::class, 'quotePdf'])->whereUuid('id')->name('session.quotes.pdf');
            Route::get('/orders', [PortalDocumentController::class, 'orders'])->name('session.orders.index');
            Route::get('/orders/{id}', [PortalDocumentController::class, 'showOrder'])->whereUuid('id')->name('session.orders.show');
            Route::get('/delivery-notes', [PortalDocumentController::class, 'deliveryNotes'])->name('session.delivery-notes.index');
            Route::get('/delivery-notes/{id}/pdf', [PortalDocumentController::class, 'deliveryNotePdf'])->whereUuid('id')->name('session.delivery-notes.pdf');
            Route::get('/invoices', [PortalDocumentController::class, 'invoices'])->name('session.invoices.index');
            Route::get('/invoices/{id}', [PortalDocumentController::class, 'showInvoice'])->whereUuid('id')->name('session.invoices.show');
            Route::get('/invoices/{id}/pdf', [PortalDocumentController::class, 'invoicePdf'])->whereUuid('id')->name('session.invoices.pdf');
            Route::get('/invoices/{id}/xml', [PortalDocumentController::class, 'invoiceXml'])->whereUuid('id')->name('session.invoices.xml');
            Route::post('/invoices/{id}/checkout', PortalCheckoutController::class)->whereUuid('id')->name('session.invoices.checkout');
            Route::get('/tickets', [PortalSupportController::class, 'index'])->name('session.tickets.index');
            Route::post('/tickets', [PortalSupportController::class, 'store'])->name('session.tickets.store');
        });
    });

    // Online quote signature (public, token-authenticated, rate limited).
    Route::prefix('public/quote-signatures')->name('public.quote-signatures.')->middleware(['locale', 'throttle:30,1'])->group(function (): void {
        Route::get('/{token}', [PublicQuoteSignatureController::class, 'show'])->name('show');
        Route::get('/{token}/pdf', [PublicQuoteSignatureController::class, 'pdf'])->name('pdf');
        Route::post('/{token}/sign', [PublicQuoteSignatureController::class, 'sign'])->name('sign');
        Route::post('/{token}/request-changes', [PublicQuoteSignatureController::class, 'requestChanges'])->name('request-changes');
    });

    // Module 045: Public token-authenticated Supplier RFQ Bidding Portal.
    Route::prefix('public/rfq-portal')->name('public.rfq-portal.')->middleware(['locale', 'throttle:30,1', 'rfq.invitation.token'])->group(function (): void {
        Route::get('/{token}', [PublicRfqPortalController::class, 'show'])->name('show');
        Route::post('/{token}/bid', [PublicRfqPortalController::class, 'submitBid'])->name('bid');
        Route::post('/{token}/decline', [PublicRfqPortalController::class, 'decline'])->name('decline');
        Route::get('/{token}/attachments/{attachment}', [PublicRfqPortalController::class, 'downloadAttachment'])->whereUuid('attachment')->name('attachments.download');
    });

    // Enterprise authentication: SSO (OpenID Connect), tenant security policy, SCIM 2.0.
    require __DIR__.'/enterprise_auth.php';

    // Public signed tracking and one-click unsubscribe routes for scheduled ERP daily reports.
    Route::prefix('reports')->name('reports.')->middleware('throttle:120,1')->group(function (): void {
        Route::match(['get', 'post'], '/unsubscribe/{preference}', [ReportTrackingController::class, 'unsubscribe'])->whereUuid('preference')->name('unsubscribe');
        Route::get('/track/open/{delivery}', [ReportTrackingController::class, 'trackOpen'])->whereUuid('delivery')->name('track.open');
        Route::get('/track/click/{delivery}', [ReportTrackingController::class, 'trackClick'])->whereUuid('delivery')->name('track.click');
    });

    // ----------------------------------------------------
    // Protected Enterprise Routes (Sanctum + Tenant + Locale)
    // ----------------------------------------------------
    Route::middleware(['auth:sanctum', 'mobile.device', 'tenant', 'locale'])->group(function (): void {

        // Every route below declares its module (config/permissions.php), except the ones listed in
        // tests/Feature/Foundation/RouteModuleAccessTest.php, which check the user themselves (own records, own profile).
        require __DIR__.'/audit.php';
        require __DIR__.'/security_center.php';

        Route::middleware('module.access:system')->group(function (): void {
            Route::post('/translations', [TranslationController::class, 'storeOrUpdate'])->name('translations.storeOrUpdate');
            Route::post('/lookups/translations', [LookupController::class, 'saveTranslation'])->name('lookups.saveTranslation');
        });

        // 1. Authentication & Context
        Route::prefix('auth')->name('auth.')->group(function (): void {
            Route::post('/logout', [AuthController::class, 'logout'])->name('logout');
            Route::post('/refresh', [AuthController::class, 'refresh'])->name('refresh');
            Route::get('/profile', [AuthController::class, 'profile'])->name('profile');
            Route::put('/password', [PasswordChangeController::class, 'update'])->middleware('throttle:password-change')->name('password.update');
            Route::get('/password-policy', [PasswordPolicyController::class, 'show'])->name('password-policy');
            Route::post('/switch-tenant', [AuthController::class, 'switchTenant'])->name('switch-tenant');
            Route::get('/two-factor', [TwoFactorController::class, 'status'])->name('two-factor.status');
            Route::get('/sessions', [SessionController::class, 'index'])->name('sessions.index');
            Route::post('/sessions/revoke-others', [SessionController::class, 'revokeOthers'])->middleware('throttle:6,1')->name('sessions.revoke-others');
            Route::delete('/sessions/{kind}/{id}', [SessionController::class, 'destroy'])->whereIn('kind', ['token', 'session'])->where('id', '[A-Za-z0-9]{1,64}')->name('sessions.destroy');
            Route::post('/two-factor/enable', [TwoFactorController::class, 'enable'])->middleware('throttle:6,1')->name('two-factor.enable');
            Route::post('/two-factor/confirm', [TwoFactorController::class, 'confirm'])->middleware('throttle:6,1')->name('two-factor.confirm');
            Route::post('/two-factor/recovery-codes', [TwoFactorController::class, 'regenerateRecoveryCodes'])->middleware('throttle:6,1')->name('two-factor.recovery-codes');
            Route::post('/two-factor/disable', [TwoFactorController::class, 'disable'])->middleware('throttle:6,1')->name('two-factor.disable');
        });

        // Interface preferences of the signed-in user (theme, density, reduced motion).
        Route::get('/user/preferences', [UserPreferencesController::class, 'show'])->name('user.preferences');
        Route::patch('/user/preferences', [UserPreferencesController::class, 'update'])->name('user.preferences.update');

        // 2. Executive Dashboard & Financial Health
        Route::prefix('dashboard')->name('dashboard.')->group(function (): void {
            Route::get('/kpi-summary', [DashboardController::class, 'kpiSummary'])->name('kpi-summary');
            Route::get('/cash-flow-forecast', [DashboardController::class, 'cashFlowForecast'])->middleware('module.access:treasury')->name('cash-flow-forecast');
            Route::get('/tax-deadlines', [DashboardController::class, 'taxDeadlines'])->name('tax-deadlines');
            Route::get('/available-widgets', [DashboardBuilderController::class, 'availableWidgets'])->name('available-widgets');
            Route::get('/layout', [DashboardBuilderController::class, 'showLayout'])->name('layout');
            Route::put('/layout', [DashboardBuilderController::class, 'updateLayout'])->name('layout.update');
            Route::post('/layout/reset', [DashboardBuilderController::class, 'resetLayout'])->name('layout.reset');
            Route::get('/data', [DashboardBuilderController::class, 'data'])->name('data');
        });

        // EU VAT number validation (VIES) with audit log
        Route::prefix('fiscal/vies')->name('fiscal.vies.')->middleware('module.access:crm')->group(function (): void {
            Route::post('/validate', [ViesValidationController::class, 'validate'])->middleware('throttle:60,1')->name('validate');
            Route::get('/logs', [ViesValidationController::class, 'logs'])->name('logs');
        });

        // 3. CRM & Contacts
        Route::prefix('crm')->name('crm.')->middleware('module.access:crm')->group(function (): void {
            Route::get('/portal-settings', [PortalSettingController::class, 'show'])->name('portal-settings.show');
            Route::put('/portal-settings', [PortalSettingController::class, 'update'])->name('portal-settings.update');
            Route::get('/clients', [CrmController::class, 'clients'])->name('clients');
            Route::get('/suppliers', [CrmController::class, 'suppliers'])->name('suppliers');
            Route::get('/contacts/{id}/statistics', [ContactInsightsController::class, 'statistics'])->name('contacts.statistics');
            Route::get('/contacts/{id}/statement', [ContactInsightsController::class, 'statement'])->name('contacts.statement');
            Route::post('/contacts/{id}/statement/email', [ContactInsightsController::class, 'emailStatement'])->name('contacts.statement.email');
            Route::apiResource('contacts', CrmController::class)->parameters(['contacts' => 'id'])->middlewareFor('show', 'audit.access:Contact,VIEWED');
            Route::post('/fiscal/lookup', [ContactFiscalController::class, 'lookup'])->name('fiscal.lookup');
            Route::post('/contacts/{id}/fiscal/verify', [ContactFiscalController::class, 'verify'])->name('contacts.fiscal.verify');
            Route::get('/contacts/{id}/overview', [ContactInsightsController::class, 'overview'])->middleware('audit.access:Contact,VIEWED')->name('contacts.overview');
            Route::get('/contacts/{id}/hierarchy', [ContactRegistryController::class, 'hierarchy'])->name('contacts.hierarchy');
            Route::get('/contacts/{id}/persons', [ContactRegistryController::class, 'persons'])->name('contacts.persons.index');
            Route::post('/contacts/{id}/persons', [ContactRegistryController::class, 'storePerson'])->name('contacts.persons.store');
            Route::put('/contacts/{id}/persons/{personId}', [ContactRegistryController::class, 'updatePerson'])->name('contacts.persons.update');
            Route::delete('/contacts/{id}/persons/{personId}', [ContactRegistryController::class, 'destroyPerson'])->name('contacts.persons.destroy');
            Route::get('/contacts/{id}/addresses', [ContactRegistryController::class, 'addresses'])->name('contacts.addresses.index');
            Route::post('/contacts/{id}/addresses', [ContactRegistryController::class, 'storeAddress'])->name('contacts.addresses.store');
            Route::put('/contacts/{id}/addresses/{addressId}', [ContactRegistryController::class, 'updateAddress'])->name('contacts.addresses.update');
            Route::post('/contacts/{id}/addresses/{addressId}/default', [ContactRegistryController::class, 'setDefaultAddress'])->name('contacts.addresses.default');
            Route::delete('/contacts/{id}/addresses/{addressId}', [ContactRegistryController::class, 'destroyAddress'])->name('contacts.addresses.destroy');
        });

        // 4. Sales, Invoicing & Cross-Border Billing
        Route::prefix('swiss-qr-bill')->name('swiss-qr-bill.')->middleware('module.access:invoicing')->group(function (): void {
            Route::post('/generate-pdf', [SwissQrBillController::class, 'generatePdf'])->name('generate-pdf');
            Route::post('/parse', [SwissQrBillController::class, 'parse'])->name('parse');
            Route::post('/validate-reference', [SwissQrBillController::class, 'validateReference'])->name('validate-reference');
        });

        Route::prefix('sales')->name('sales.')->middleware('module.access:invoicing')->group(function (): void {
            Route::apiResource('invoices', InvoiceController::class)->parameters(['invoices' => 'id'])->middlewareFor('show', 'audit.access:Invoice,VIEWED');
            Route::post('/invoices/{id}/generate-sdi-xml', [InvoiceController::class, 'generateSdiXml'])->middleware('audit.access:Invoice,EXPORTED,fatturapa-xml')->name('invoices.generate-sdi-xml');
            Route::post('/invoices/{id}/generate-qr-bill', [InvoiceController::class, 'generateQrBill'])->middleware('deprecated:/api/v1/sales/invoices/{id}/qr-bill')->name('invoices.generate-qr-bill');
            Route::get('/invoices/{id}/download-qr-bill', [InvoiceController::class, 'downloadQrBill'])->middleware(['deprecated:/api/v1/sales/invoices/{id}/qr-bill', 'audit.access:Invoice,EXPORTED,swiss-qr-bill'])->name('invoices.download-qr-bill');
            Route::get('/invoices/{id}/qr-bill', [InvoiceQrBillController::class, 'show'])->middleware('audit.access:Invoice,EXPORTED,swiss-qr-bill')->name('invoices.qr-bill');
            Route::get('/invoices/{id}/cross-border-readiness', [ForeignTradeController::class, 'readiness'])->name('invoices.cross-border-readiness');
            Route::post('/invoices/{id}/evaluate-customs-origin', [InvoiceCustomsOriginController::class, 'evaluate'])->name('invoices.evaluate-customs-origin');
            Route::get('/invoices/{id}/payments', [InvoicePaymentController::class, 'index'])->name('invoices.payments.index');
            Route::post('/invoices/{id}/payments', [InvoicePaymentController::class, 'store'])->name('invoices.payments.store');
            Route::post('/invoices/{id}/convert-proforma', [InvoicePaymentController::class, 'convertProforma'])->name('invoices.convert-proforma');
            Route::get('/invoices/{id}/reminders', [PaymentReminderController::class, 'index'])->name('invoices.reminders.index');
            Route::post('/invoices/{id}/reminders', [PaymentReminderController::class, 'store'])->name('invoices.reminders.store');

            Route::post('/invoices/send-sdi-bulk', [InvoiceSdiController::class, 'sendBulk'])->name('invoices.send-sdi-bulk');
            Route::post('/invoices/{id}/send-sdi', [InvoiceSdiController::class, 'send'])->name('invoices.send-sdi');
            Route::get('/invoices/{id}/sdi-logs', [InvoiceSdiController::class, 'logs'])->name('invoices.sdi-logs');

            Route::get('/payment-imports', [PaymentImportController::class, 'index'])->name('payment-imports.index');
            Route::post('/payment-imports', [PaymentImportController::class, 'store'])->name('payment-imports.store');
            Route::get('/payment-imports/{id}', [PaymentImportController::class, 'show'])->name('payment-imports.show');
            Route::post('/payment-imports/{id}/lines/{lineId}/match', [PaymentImportController::class, 'matchLine'])->name('payment-imports.lines.match');

            Route::apiResource('quotes', QuoteController::class)->parameters(['quotes' => 'id']);
            Route::post('/quotes/{id}/convert-to-order', [QuoteController::class, 'convertToOrder'])->name('quotes.convert-to-order');
            Route::post('/quotes/{id}/invoice', [QuoteController::class, 'createInvoice'])->name('quotes.invoice');
            Route::post('/quotes/{id}/delivery-note', [QuoteController::class, 'createDeliveryNote'])->name('quotes.delivery-note');
            Route::post('/quotes/{id}/signature', [QuoteController::class, 'sign'])->name('quotes.signature');
            Route::post('/quotes/expire', [QuoteRevisionController::class, 'expire'])->name('quotes.expire');
            Route::post('/quotes/{id}/revise', [QuoteRevisionController::class, 'revise'])->whereUuid('id')->name('quotes.revise');

            // CPQ lite: margin simulation, revision comparison, tiered approval, signature links, PDF preview.
            Route::get('/quotes/{id}/cpq', [QuoteCpqController::class, 'show'])->whereUuid('id')->name('quotes.cpq');
            Route::get('/quotes/{id}/margin', [QuoteCpqController::class, 'margin'])->whereUuid('id')->name('quotes.margin');
            Route::post('/quotes/{id}/simulate', [QuoteCpqController::class, 'simulate'])->whereUuid('id')->name('quotes.simulate');
            Route::get('/quotes/{id}/revisions', [QuoteCpqController::class, 'revisions'])->whereUuid('id')->name('quotes.revisions');
            Route::get('/quotes/{id}/diff/{otherId}', [QuoteCpqController::class, 'diff'])->whereUuid(['id', 'otherId'])->name('quotes.diff');
            Route::get('/quotes/{id}/approvals', [QuoteCpqController::class, 'approvals'])->whereUuid('id')->name('quotes.approvals.index');
            Route::post('/quotes/{id}/approvals/submit', [QuoteCpqController::class, 'submitApproval'])->whereUuid('id')->name('quotes.approvals.submit');
            Route::post('/quotes/{id}/approvals/approve', [QuoteCpqController::class, 'approve'])->whereUuid('id')->name('quotes.approvals.approve');
            Route::post('/quotes/{id}/approvals/reject', [QuoteCpqController::class, 'reject'])->whereUuid('id')->name('quotes.approvals.reject');
            Route::post('/quotes/{id}/signature-links', [QuoteCpqController::class, 'createSignatureLink'])->whereUuid('id')->name('quotes.signature-links.store');
            Route::get('/quotes/{id}/signature-requests', [QuoteCpqController::class, 'signatureRequests'])->whereUuid('id')->name('quotes.signature-requests.index');
            Route::post('/quotes/{id}/signature-requests/{requestId}/revoke', [QuoteCpqController::class, 'revokeSignatureLink'])->whereUuid(['id', 'requestId'])->name('quotes.signature-requests.revoke');
            Route::get('/quotes/{id}/signature-requests/{requestId}/verify', [QuoteCpqController::class, 'verifySignature'])->whereUuid(['id', 'requestId'])->name('quotes.signature-requests.verify');
            Route::get('/quotes/{id}/preview-pdf', [QuoteCpqController::class, 'previewPdf'])->whereUuid('id')->name('quotes.preview-pdf');
            Route::get('/quote-approval-tiers', [QuoteApprovalTierController::class, 'index'])->name('quote-approval-tiers.index');
            Route::post('/quote-approval-tiers', [QuoteApprovalTierController::class, 'store'])->name('quote-approval-tiers.store');
            Route::put('/quote-approval-tiers/{id}', [QuoteApprovalTierController::class, 'update'])->whereUuid('id')->name('quote-approval-tiers.update');
            Route::delete('/quote-approval-tiers/{id}', [QuoteApprovalTierController::class, 'destroy'])->whereUuid('id')->name('quote-approval-tiers.destroy');

            // Order fulfilment: credit check on confirmation, availability to promise, reservations, backorders.
            Route::post('/orders/{id}/confirm', [SalesOrderFulfillmentController::class, 'confirm'])->whereUuid('id')->name('orders.confirm');
            Route::post('/orders/{id}/cancel', [SalesOrderFulfillmentController::class, 'cancel'])->whereUuid('id')->name('orders.cancel');
            Route::get('/orders/{id}/availability', [SalesOrderFulfillmentController::class, 'availability'])->whereUuid('id')->name('orders.availability');
            Route::post('/orders/{id}/reserve', [SalesOrderFulfillmentController::class, 'reserve'])->whereUuid('id')->name('orders.reserve');
            Route::get('/backorders', [SalesOrderFulfillmentController::class, 'backorders'])->name('backorders.index');
            Route::get('/kpis', SalesKpiController::class)->name('kpis');

            // Price determination and promotions.
            Route::get('/pricing/price', [SalesPricingController::class, 'price'])->name('pricing.price');
            Route::apiResource('discount-policies', SalesPricingController::class)->parameters(['discount-policies' => 'id'])->where(['id' => '[0-9a-fA-F-]{36}']);

            // Sales returns (RMA).
            Route::get('/returns', [SalesReturnController::class, 'index'])->name('returns.index');
            Route::post('/returns', [SalesReturnController::class, 'store'])->name('returns.store');
            Route::get('/returns/{id}', [SalesReturnController::class, 'show'])->whereUuid('id')->name('returns.show');
            Route::post('/returns/{id}/approve', [SalesReturnController::class, 'approve'])->whereUuid('id')->name('returns.approve');
            Route::post('/returns/{id}/reject', [SalesReturnController::class, 'reject'])->whereUuid('id')->name('returns.reject');
            Route::post('/returns/{id}/cancel', [SalesReturnController::class, 'cancel'])->whereUuid('id')->name('returns.cancel');
            Route::post('/returns/{id}/receive', [SalesReturnController::class, 'receive'])->whereUuid('id')->name('returns.receive');
            Route::post('/returns/{id}/credit-note', [SalesReturnController::class, 'credit'])->whereUuid('id')->name('returns.credit-note');

            Route::apiResource('orders', SalesOrderController::class)->parameters(['orders' => 'id']);
            Route::post('/orders/{id}/delivery-notes', [SalesOrderController::class, 'createDeliveryNote'])->name('orders.delivery-notes.store');
            Route::post('/orders/{id}/invoice', [SalesOrderController::class, 'createInvoice'])->name('orders.invoice');
            Route::post('/orders/{id}/deposit-invoice', [SalesOrderController::class, 'createDepositInvoice'])->name('orders.deposit-invoice');
            Route::get('/order-lines', [SalesOrderLineController::class, 'index'])->name('order-lines.index');

            Route::apiResource('delivery-notes', DeliveryNoteController::class)->only(['index', 'show', 'destroy'])->parameters(['delivery-notes' => 'id']);
            Route::post('/delivery-notes/{id}/invoice', [DeliveryNoteController::class, 'createInvoice'])->name('delivery-notes.invoice');
        });

        // 4.1 Recurring Contracts, Subscriptions & Periodic Billing Engine (Issue #138)
        Route::middleware('module.access:invoicing')->group(function (): void {
            // Price index registry (shared / tenant-specific ISTAT FOI & Swiss IPC)
            Route::get('/price-indices', [PriceIndexRateController::class, 'index'])->name('price-indices.index');
            Route::post('/price-indices', [PriceIndexRateController::class, 'store'])->name('price-indices.store');

            // Recurring Billing Runs
            Route::get('/recurring-billing/preview', [RecurringBillingRunController::class, 'preview'])->name('recurring-billing.preview');
            Route::get('/recurring-billing/runs', [RecurringBillingRunController::class, 'index'])->name('recurring-billing.runs.index');
            Route::post('/recurring-billing/runs', [RecurringBillingRunController::class, 'store'])->name('recurring-billing.runs.store');
            Route::get('/recurring-billing/runs/{id}', [RecurringBillingRunController::class, 'show'])->whereUuid('id')->name('recurring-billing.runs.show');

            // Recurring Contracts CRUD & Lifecycle actions
            Route::get('/recurring-contracts/metrics', [RecurringContractController::class, 'metrics'])->name('recurring-contracts.metrics');
            Route::post('/recurring-contracts/{id}/activate', [RecurringContractController::class, 'activate'])->whereUuid('id')->name('recurring-contracts.activate');
            Route::post('/recurring-contracts/{id}/suspend', [RecurringContractController::class, 'suspend'])->whereUuid('id')->name('recurring-contracts.suspend');
            Route::post('/recurring-contracts/{id}/cancel', [RecurringContractController::class, 'cancel'])->whereUuid('id')->name('recurring-contracts.cancel');
            Route::post('/recurring-contracts/{id}/renew', [RecurringContractController::class, 'renew'])->whereUuid('id')->name('recurring-contracts.renew');
            Route::post('/recurring-contracts/{id}/apply-indexation', [RecurringContractController::class, 'applyIndexation'])->whereUuid('id')->name('recurring-contracts.apply-indexation');
            Route::post('/recurring-contracts/{id}/bill-now', [RecurringContractController::class, 'billNow'])->whereUuid('id')->name('recurring-contracts.bill-now');

            Route::get('/recurring-contracts', [RecurringContractController::class, 'index'])->name('recurring-contracts.index');
            Route::post('/recurring-contracts', [RecurringContractController::class, 'store'])->name('recurring-contracts.store');
            Route::get('/recurring-contracts/{id}', [RecurringContractController::class, 'show'])->whereUuid('id')->name('recurring-contracts.show');
            Route::put('/recurring-contracts/{id}', [RecurringContractController::class, 'update'])->whereUuid('id')->name('recurring-contracts.update');
            Route::delete('/recurring-contracts/{id}', [RecurringContractController::class, 'destroy'])->whereUuid('id')->name('recurring-contracts.destroy');
        });

        // Global customs reference catalogs: readable by every member, written through the customs.manage gate
        Route::prefix('catalog')->name('catalog.')->group(function (): void {
            Route::apiResource('customs-taric-codes', CustomsTaricCodeController::class)->parameters(['customs-taric-codes' => 'id']);
            Route::apiResource('free-trade-agreements', FreeTradeAgreementController::class)->parameters(['free-trade-agreements' => 'id']);
        });

        Route::prefix('foreign-trade')->name('foreign-trade.')->middleware('module.access:customs')->group(function (): void {
            Route::post('/customs-value', [ForeignTradeController::class, 'customsValue'])->name('customs-value');
            Route::post('/vat-regime', [ForeignTradeController::class, 'vatRegime'])->name('vat-regime');
        });

        // 4b. Catalog, Price Lists & Payment Terms
        Route::prefix('catalog')->name('catalog.')->middleware('module.access:invoicing')->group(function (): void {
            Route::apiResource('categories', ProductCategoryController::class)->parameters(['categories' => 'id']);
            Route::apiResource('brands', ProductBrandController::class)->parameters(['brands' => 'id']);
            Route::apiResource('units', UnitOfMeasureController::class)->parameters(['units' => 'id']);
            Route::get('/price-lists/resolve-price', [PriceListController::class, 'resolve'])->name('price-lists.resolve-price');
            Route::apiResource('price-lists', PriceListController::class)->parameters(['price-lists' => 'id']);
            Route::get('/payment-terms/{id}/schedule', [PaymentTermController::class, 'schedule'])->name('payment-terms.schedule');
            Route::apiResource('payment-terms', PaymentTermController::class)->parameters(['payment-terms' => 'id']);
        });

        // 4c. Subscriptions (recurring billing): deprecated, served by the subscription engine of modules/19_SubscriptionBilling.
        Route::middleware(['module.access:subscriptions', 'deprecated:/api/v1/sub/contracts'])->group(function (): void {
            // Only UUIDs: /subscriptions/plans, /usage, /metrics... belong to the subscription engine.
            Route::prefix('subscriptions')->name('subscriptions.')->whereUuid('id')->group(function (): void {
                Route::post('/{id}/pause', [SubscriptionController::class, 'pause'])->name('pause');
                Route::post('/{id}/resume', [SubscriptionController::class, 'resume'])->name('resume');
                Route::post('/{id}/cancel', [SubscriptionController::class, 'cancel'])->name('cancel');
                Route::post('/{id}/bill', [SubscriptionController::class, 'bill'])->name('bill');
                Route::get('/{id}/runs', [SubscriptionController::class, 'runs'])->name('runs');
            });
            Route::apiResource('subscriptions', SubscriptionController::class)->parameters(['subscriptions' => 'id'])->where(['id' => '[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}']);
        });
        // 4d. Alerts & Loyalty cards
        // Alerts sit on contacts and sales documents; loyalty cards are part of the sales cycle.
        Route::middleware('module.access:invoicing')->group(function (): void {
            Route::get('/alerts/active', [AlertController::class, 'active'])->name('alerts.active');
            Route::apiResource('alerts', AlertController::class)->parameters(['alerts' => 'id']);
            Route::prefix('loyalty-cards')->name('loyalty-cards.')->group(function (): void {
                Route::get('/{id}/transactions', [LoyaltyCardController::class, 'transactions'])->name('transactions.index');
                Route::post('/{id}/transactions', [LoyaltyCardController::class, 'storeTransaction'])->name('transactions.store');
            });
            Route::apiResource('loyalty-cards', LoyaltyCardController::class)->parameters(['loyalty-cards' => 'id']);
        });
        // A document or an attachment belongs to several modules: the controllers check the module of the record.
        Route::post('/documents/{type}/{id}/email', [DocumentEmailController::class, 'store'])->name('documents.email.store');
        Route::get('/documents/{type}/{id}/emails', [DocumentEmailController::class, 'index'])->name('documents.email.index');
        Route::get('/documents/{type}/{id}/pdf', [DocumentPdfController::class, 'show'])->middleware('audit.access:{type},EXPORTED,pdf')->name('documents.pdf');
        Route::get('/attachments', [AttachmentController::class, 'index'])->name('attachments.index');
        Route::post('/attachments', [AttachmentController::class, 'store'])->name('attachments.store');
        Route::get('/attachments/{id}/download', [AttachmentController::class, 'download'])->name('attachments.download');
        Route::delete('/attachments/{id}', [AttachmentController::class, 'destroy'])->name('attachments.destroy');
        // 4e. E-commerce channels (WooCommerce, Shopify, PrestaShop)
        Route::prefix('ecommerce')->name('ecommerce.')->middleware('module.access:integrations')->group(function (): void {
            Route::post('/channels/{id}/test-connection', [EcommerceChannelController::class, 'testConnection'])->name('channels.test-connection');
            Route::post('/channels/{id}/sync', [EcommerceChannelController::class, 'sync'])->name('channels.sync');
            Route::apiResource('channels', EcommerceChannelController::class)->parameters(['channels' => 'id']);
        });
        // 5. Purchasing & Accounts Payable (AP)
        Route::prefix('purchases')->name('purchases.')->middleware('module.access:procurement')->group(function (): void {
            Route::get('/requests', [PurchasesController::class, 'requests'])->name('requests');
            Route::get('/orders', [PurchasesController::class, 'orders'])->name('orders');
            Route::get('/passive-invoices', [PurchasesController::class, 'passiveInvoices'])->middleware('audit.access:PassiveInvoice,VIEWED')->name('passive-invoices');
            Route::post('/passive-invoices/import-sdi', [PurchasesController::class, 'importSdi'])->middleware('deprecated:/api/v1/purchases/passive-invoices/receive-xml')->name('passive-invoices.import-sdi');
            Route::post('/passive-invoices/scan-qr-bill', [PurchasesController::class, 'scanQrBill'])->name('passive-invoices.scan-qr-bill');
            // Paying suppliers moves money: the treasury roles too.
            Route::post('/export-pain001', [PurchasesController::class, 'exportPain001'])->middleware('module.access:treasury')->name('export-pain001');
            Route::post('/orders', [PurchaseOrderController::class, 'store'])->name('orders.store');
            Route::get('/orders/{id}', [PurchaseOrderController::class, 'show'])->name('orders.show');
            Route::put('/orders/{id}', [PurchaseOrderController::class, 'update'])->name('orders.update');
            Route::post('/orders/{id}/confirm', [PurchaseOrderController::class, 'confirm'])->name('orders.confirm');
            Route::post('/orders/{id}/receive', [PurchaseOrderController::class, 'receive'])->name('orders.receive');
            Route::get('/goods-receipts', [PurchaseOrderController::class, 'receipts'])->name('goods-receipts.index');
            Route::get('/goods-receipts/{id}', [PurchaseOrderController::class, 'showReceipt'])->name('goods-receipts.show');
            Route::middleware('module.access:ledger')->group(function (): void {
                Route::get('/cost-rules', [SupplierCostRuleController::class, 'index'])->name('cost-rules.index');
                Route::post('/cost-rules', [SupplierCostRuleController::class, 'store'])->name('cost-rules.store');
                Route::delete('/cost-rules/{id}', [SupplierCostRuleController::class, 'destroy'])->name('cost-rules.destroy');
                Route::put('/supplier-invoices/{id}/cost-account', [SupplierCostRuleController::class, 'overrideCostAccount'])->name('supplier-invoices.cost-account');
                Route::put('/supplier-invoices/{id}/lines/{lineId}/competence', [SupplierCostRuleController::class, 'updateLineCompetence'])->name('supplier-invoices.lines.competence');
            });

            Route::get('/supplier-invoices/{id}/lines', [SupplierCostRuleController::class, 'lines'])->name('supplier-invoices.lines');
            Route::get('/supplier-invoices', [SupplierInvoiceController::class, 'index'])->name('supplier-invoices.index');
            Route::get('/supplier-invoices/{id}', [SupplierInvoiceController::class, 'show'])->name('supplier-invoices.show');
            Route::post('/supplier-invoices/{id}/mark-paid', [SupplierInvoiceController::class, 'markPaid'])->middleware('module.access:treasury')->name('supplier-invoices.mark-paid');
            Route::post('/passive-invoices/receive-xml', [SupplierInvoiceController::class, 'receiveXml'])->name('passive-invoices.receive-xml');
            Route::post('/passive-invoices/{id}/self-invoice', [SupplierInvoiceController::class, 'selfInvoice'])->name('passive-invoices.self-invoice');
        });

        // 6. Treasury, Banking & Cash Management (Enterprise module mounted in modules/24_Treasury)
        Route::prefix('treasury')->name('treasury.')->middleware('module.access:treasury')->group(function (): void {
            Route::get('/transactions', [TreasuryController::class, 'transactions'])->name('transactions');
            Route::post('/reconciliation/auto-match', [TreasuryController::class, 'autoMatch'])->name('reconciliation.auto-match');
            Route::post('/import-camt', [TreasuryController::class, 'importCamt'])->middleware('deprecated:/api/v1/sales/payment-imports')->name('import-camt');
            Route::post('/import-cbi', [TreasuryController::class, 'importCbi'])->name('import-cbi');
        });

        // 7. Inventory & Logistics
        Route::prefix('inventory')->name('inventory.')->middleware('module.access:inventory')->group(function (): void {
            Route::get('/products', [InventoryController::class, 'products'])->name('products');
            Route::post('/products', [InventoryController::class, 'storeProduct'])->name('products.store');
            Route::get('/products/{id}', [InventoryController::class, 'showProduct'])->whereUuid('id')->name('products.show');
            Route::put('/products/{id}', [InventoryController::class, 'updateProduct'])->whereUuid('id')->name('products.update');
            Route::delete('/products/{id}', [InventoryController::class, 'destroyProduct'])->whereUuid('id')->name('products.destroy');
            Route::get('/delivery-notes', [InventoryController::class, 'deliveryNotes'])->name('delivery-notes');
            Route::get('/stock-levels', [StockController::class, 'levels'])->name('stock-levels');
            // Deprecated: no approval and no ledger entry; the successor is the Inventory adjustment flow
            Route::post('/stock-adjustments', [StockController::class, 'adjust'])->middleware('deprecated:/api/v1/inventory/adjustments')->name('stock-adjustments.store');
            Route::get('/products/variants/{variantId}', [ProductVariantController::class, 'show'])->name('products.variants.show');
            Route::put('/products/variants/{variantId}', [ProductVariantController::class, 'update'])->name('products.variants.update');
            Route::delete('/products/variants/{variantId}', [ProductVariantController::class, 'destroy'])->name('products.variants.destroy');
            Route::get('/products/{parentId}/variants', [ProductVariantController::class, 'index'])->name('products.variants.index');
            Route::post('/products/{parentId}/variants', [ProductVariantController::class, 'store'])->name('products.variants.store');
            Route::post('/products/{parentId}/variants/generate', [ProductVariantController::class, 'generate'])->name('products.variants.generate');
            Route::get('/products/{id}/barcode', [ProductBarcodeController::class, 'show'])->name('products.barcode');
            Route::get('/labels/presets', [ProductLabelController::class, 'presets'])->name('labels.presets');
            Route::post('/labels/print', [ProductLabelController::class, 'print'])->name('labels.print');
        });

        // 8. Service Tickets & Field Assistance (Rapportini)
        Route::prefix('field-service')->name('field-service.')->middleware('module.access:service')->group(function (): void {
            Route::get('/tickets', [FieldServiceController::class, 'tickets'])->name('tickets');
            Route::get('/work-orders', [FieldServiceController::class, 'workOrders'])->name('work-orders');
            Route::post('/work-orders/{id}/sign', [FieldServiceController::class, 'signWorkOrder'])->middleware('deprecated:/api/v1/field-service/work-orders/{id}/signature')->name('work-orders.sign');
            Route::post('/work-orders', [WorkOrderController::class, 'store'])->name('work-orders.store');
            Route::get('/work-orders/{id}', [WorkOrderController::class, 'show'])->name('work-orders.show');
            Route::put('/work-orders/{id}', [WorkOrderController::class, 'update'])->name('work-orders.update');
            Route::post('/work-orders/{id}/complete', [WorkOrderController::class, 'complete'])->name('work-orders.complete');
            Route::post('/work-orders/{id}/signature', [WorkOrderController::class, 'signature'])->name('work-orders.signature');
            // Billing a job is an invoicing action, whoever did the job.
            Route::post('/work-orders/{id}/invoice', [WorkOrderController::class, 'invoice'])->middleware('module.access:invoicing')->name('work-orders.invoice');
        });

        // Module 01: Service Reports (Rapportini di Intervento)
        Route::prefix('service-reports')->name('service-reports.')->middleware('module.access:service')->group(function (): void {
            Route::post('/generate-consolidated-invoice', [ServiceReportController::class, 'generateConsolidatedInvoice'])->middleware('module.access:invoicing')->name('generate-consolidated-invoice');
            Route::get('/', [ServiceReportController::class, 'index'])->name('index');
            Route::post('/', [ServiceReportController::class, 'store'])->name('store');
            Route::get('/{id}', [ServiceReportController::class, 'show'])->name('show');
            Route::put('/{id}', [ServiceReportController::class, 'update'])->name('update');
            Route::patch('/{id}', [ServiceReportController::class, 'update'])->name('patch');
            Route::delete('/{id}', [ServiceReportController::class, 'destroy'])->name('destroy');
            Route::post('/{id}/sign', [ServiceReportController::class, 'sign'])->name('sign');
            Route::post('/{id}/generate-invoice', [ServiceReportController::class, 'generateInvoice'])->middleware('module.access:invoicing')->name('generate-invoice');
            Route::post('/{id}/upload-photo', [ServiceReportController::class, 'uploadPhoto'])->name('upload-photo');
            Route::get('/{id}/pdf', [ServiceReportController::class, 'pdf'])->name('pdf');
        });

        // Module 10: Scheduling & Appointments
        Route::prefix('appointments')->name('appointments.')->middleware('module.access:service')->group(function (): void {
            Route::get('/calendar', [AppointmentController::class, 'calendar'])->name('calendar');
            Route::post('/check-conflicts', [AppointmentController::class, 'checkConflicts'])->name('check-conflicts');
            Route::get('/', [AppointmentController::class, 'index'])->name('index');
            Route::post('/', [AppointmentController::class, 'store'])->name('store');
            Route::get('/{id}', [AppointmentController::class, 'show'])->name('show');
            Route::put('/{id}', [AppointmentController::class, 'update'])->name('update');
            Route::patch('/{id}', [AppointmentController::class, 'update'])->name('patch');
            Route::delete('/{id}', [AppointmentController::class, 'destroy'])->name('destroy');
            Route::post('/{id}/cancel', [AppointmentController::class, 'cancel'])->name('cancel');
            Route::post('/{id}/convert-to-service-report', [AppointmentController::class, 'convertToServiceReport'])->name('convert-to-service-report');
        });

        // 9. Automotive & Tire Center (Gommista)
        Route::prefix('automotive')->name('automotive.')->middleware('module.access:automotive')->group(function (): void {
            Route::get('/vehicles', [AutomotiveController::class, 'vehicles'])->name('vehicles');
            Route::post('/tire-hotel/check-in', [AutomotiveController::class, 'tireHotelCheckIn'])->name('tire-hotel.check-in');
            Route::post('/tire-hotel/{id}/check-out', [AutomotiveController::class, 'tireHotelCheckOut'])->name('tire-hotel.check-out');
            Route::get('/tire-hotel/seasonal-switch-plan', [AutomotiveController::class, 'seasonalSwitchPlan'])->name('tire-hotel.seasonal-switch-plan');
            Route::get('/inspections/due-list', [AutomotiveController::class, 'inspectionsDueList'])->name('inspections.due-list');
            Route::post('/inspections/{id}/complete', [AutomotiveController::class, 'completeInspection'])->name('inspections.complete');
        });

        // 10. Fleet Rental
        Route::prefix('rent')->name('rent.')->middleware('module.access:automotive')->group(function (): void {
            Route::get('/vehicles', [FleetRentalController::class, 'vehicles'])->name('vehicles');
            Route::get('/bookings', [FleetRentalController::class, 'bookings'])->name('bookings');
            Route::post('/check-in-inspection', [FleetRentalController::class, 'checkInInspection'])->name('check-in-inspection');
            Route::post('/check-out-inspection', [FleetRentalController::class, 'checkOutInspection'])->name('check-out-inspection');
        });

        // 11. Construction & Craftsmen (Cantieri)
        Route::prefix('construction')->name('construction.')->middleware('module.access:construction')->group(function (): void {
            Route::get('/sites', [ConstructionController::class, 'sites'])->name('sites');
            Route::get('/sal', [ConstructionController::class, 'sal'])->name('sal');
            Route::post('/sal', [ConstructionController::class, 'storeSal'])->name('sal.store');
            Route::get('/conformity-certificates', [ConstructionController::class, 'conformityCertificates'])->name('conformity-certificates');
        });

        // 12. Professional Practices (Fascicoli)
        Route::prefix('professionals')->name('professionals.')->middleware('module.access:professionals')->group(function (): void {
            Route::get('/cases', [ProfessionalsController::class, 'cases'])->name('cases');
            Route::get('/time-logs', [ProfessionalsController::class, 'timeLogs'])->name('time-logs');
            Route::post('/time-logs', [ProfessionalsController::class, 'logActivity'])->name('time-logs.store');
            Route::get('/fee-notes', [ProfessionalsController::class, 'feeNotes'])->name('fee-notes');
            Route::post('/fee-notes', [ProfessionalsController::class, 'storeFeeNote'])->name('fee-notes.store');
        });

        // 14. Retail & POS
        Route::prefix('retail')->name('retail.')->middleware('module.access:fiscal_retail')->group(function (): void {
            Route::get('/pos/sessions', [PosSessionController::class, 'index'])->name('pos.sessions');
            Route::get('/pos/terminals', [PosTerminalController::class, 'index'])->name('pos.terminals.index');
            Route::post('/pos/terminals', [PosTerminalController::class, 'store'])->name('pos.terminals.store');
            Route::post('/pos/sessions', [PosSessionController::class, 'store'])->name('pos.sessions.store');
            Route::post('/pos/sessions/{id}/close', [PosSessionController::class, 'close'])->name('pos.sessions.close');
            Route::get('/pos/sessions/{id}/report', [PosSessionController::class, 'report'])->name('pos.sessions.report');
            Route::post('/pos/sales', [PosSaleController::class, 'store'])->name('pos.sales.store');
            Route::get('/pos/sales/{id}', [PosSaleController::class, 'show'])->name('pos.sales.show');
            Route::post('/pos/sales/{id}/refund', [PosSaleController::class, 'refund'])->name('pos.sales.refund');
            Route::post('/pos/sales/{id}/rt-transmit', [PosSaleController::class, 'rtTransmit'])->name('pos.sales.rt-transmit');
        });

        // 15. Time & Attendance (Rilevazione Presenze)
        Route::prefix('time-attendance')->name('time-attendance.')->middleware('deprecated:/api/v1/hr/time/events')->group(function (): void {
            Route::get('/entries', [TimeAttendanceController::class, 'index'])->name('entries');
            Route::post('/clock-in', [TimeAttendanceController::class, 'clockIn'])->name('clock-in');
            Route::post('/clock-out', [TimeAttendanceController::class, 'clockOut'])->name('clock-out');
            Route::get('/compliance-check', [TimeAttendanceController::class, 'complianceCheck'])->name('compliance-check');
            Route::get('/monthly-report', [TimeAttendanceController::class, 'monthlyReport'])->name('monthly-report');
        });

        // 16. Cross-Border HR & Payroll
        Route::prefix('hr')->name('hr.')->middleware('module.access:hr')->group(function (): void {
            Route::get('/frontalieri', [HrController::class, 'frontalieri'])->name('frontalieri');
            Route::get('/withholding-taxes', [HrController::class, 'withholdingTaxes'])->name('withholding-taxes');
        });

        // Module 12: Expense Tracking & Receipts
        Route::prefix('expenses')->name('expenses.')->group(function (): void {
            Route::get('/export', [ExpenseController::class, 'export'])->name('export');
            Route::get('/reports/summary', [ExpenseController::class, 'summary'])->name('summary');
            Route::post('/{id}/attachments', [ExpenseController::class, 'uploadAttachment'])->name('attachments.store');
            Route::get('/{id}/attachments/{attachmentId}/download', [ExpenseController::class, 'downloadAttachment'])->name('attachments.download');
        });
        Route::apiResource('expenses', ExpenseController::class)->parameters(['expenses' => 'id']);

        // 17. Fiscal & Statutory Accounting
        Route::prefix('accounting')->name('accounting.')->middleware('module.access:ledger')->group(function (): void {
            Route::get('/chart-of-accounts', [AccountingController::class, 'chartOfAccounts'])->middleware('deprecated:/api/v1/general-ledger/accounts')->name('chart-of-accounts');
            Route::get('/ledger-entries', [AccountingController::class, 'ledgerEntries'])->middleware('deprecated:/api/v1/general-ledger/journals')->name('ledger-entries');
            Route::post('/ledger-entries', [AccountingController::class, 'storeLedgerEntry'])->middleware('deprecated:/api/v1/general-ledger/journals')->name('ledger-entries.store');
            Route::get('/vat-settlements', [AccountingController::class, 'vatSettlements'])->middleware('deprecated:/api/v1/general-ledger/tax-settlements')->name('vat-settlements');
            Route::get('/vendor-aging', VendorAgingController::class)->name('vendor-aging');
            Route::get('/general-ledger', [GeneralLedgerController::class, 'index'])->name('general-ledger');
            Route::get('/general-ledger/export', [GeneralLedgerController::class, 'export'])->name('general-ledger.export');
        });

        // 17b. Italian tax regimes (issue #286): fiscal preview, stamp duty, withholdings, ENASARCO
        Route::prefix('tax')->name('tax.')->middleware('module.access:invoicing')->group(function (): void {
            Route::post('/preview', FiscalPreviewController::class)->name('preview');
            Route::get('/stamp-duty/quarterly', StampDutyReportController::class)->name('stamp-duty.quarterly');
            Route::get('/withholdings/report', WithholdingReportController::class)->name('withholdings.report');
            Route::get('/enasarco/status', EnasarcoStatusController::class)->name('enasarco.status');
        });

        // 18. Settings & Multi-Tenant Management
        // Banking: statement import and reconciliation
        Route::prefix('banking')->name('banking.')->middleware('module.access:treasury')->group(function (): void {
            Route::get('/statements', [BankStatementController::class, 'index'])->name('statements.index');
            Route::post('/statements/import', [BankStatementController::class, 'import'])->name('statements.import');
            Route::post('/statements/lines/{lineId}/manual-match', [BankStatementController::class, 'manualMatch'])->name('statements.lines.manual-match');
            Route::post('/statements/lines/{lineId}/categorize', [BankStatementController::class, 'categorize'])->name('statements.lines.categorize');
            Route::post('/statements/lines/{lineId}/unmatch', [BankStatementController::class, 'unmatch'])->name('statements.lines.unmatch');
            Route::get('/statements/{id}', [BankStatementController::class, 'show'])->name('statements.show');
            Route::post('/statements/{id}/reconcile', [BankStatementController::class, 'reconcile'])->name('statements.reconcile');
            Route::get('/reconciliation-rules', [BankReconciliationRuleController::class, 'index'])->name('reconciliation-rules.index');
            Route::post('/reconciliation-rules', [BankReconciliationRuleController::class, 'store'])->name('reconciliation-rules.store');
            Route::put('/reconciliation-rules/{ruleId}', [BankReconciliationRuleController::class, 'update'])->whereUuid('ruleId')->name('reconciliation-rules.update');
            Route::delete('/reconciliation-rules/{ruleId}', [BankReconciliationRuleController::class, 'destroy'])->whereUuid('ruleId')->name('reconciliation-rules.destroy');

            // ISO 20022: camt.053 / camt.054 import, manual matching queue, pain.001 payment files
            Route::post('/iso20022/import', [Iso20022Controller::class, 'import'])->name('iso20022.import');
            Route::post('/iso20022/pain001/export', [Iso20022Controller::class, 'pain001Export'])->name('iso20022.pain001.export');
            Route::post('/iso20022/upload', [Iso20022HubController::class, 'upload'])->name('iso20022.upload');
            Route::get('/reconciliation/exceptions', [Iso20022HubController::class, 'exceptions'])->name('reconciliation.exceptions');
            Route::get('/reconciliation/transactions', [Iso20022Controller::class, 'transactions'])->name('reconciliation.transactions');
            Route::post('/reconciliation/transactions/{lineId}/match', [BankStatementController::class, 'manualMatch'])->whereUuid('lineId')->name('reconciliation.transactions.match');
        });

        // System: manual tenant backups
        Route::prefix('system')->name('system.')->middleware('module.access:system')->group(function (): void {
            Route::get('/backups', [TenantBackupController::class, 'index'])->name('backups.index');
            Route::get('/backups/status', [TenantBackupController::class, 'status'])->name('backups.status');
            Route::post('/backups', [TenantBackupController::class, 'store'])->middleware('throttle:sensitive-system')->name('backups.store');
            Route::post('/backups/restore-upload', [TenantBackupController::class, 'restoreUpload'])->middleware('throttle:sensitive-system')->name('backups.restore-upload');
            Route::get('/backups/{id}', [TenantBackupController::class, 'show'])->name('backups.show');
            Route::post('/backups/{id}/restore', [TenantBackupController::class, 'restore'])->middleware('throttle:sensitive-system')->name('backups.restore');
            Route::get('/backups/{id}/download', [TenantBackupController::class, 'download'])->middleware('throttle:sensitive-system')->name('backups.download');
            Route::delete('/backups/{id}', [TenantBackupController::class, 'destroy'])->name('backups.destroy');
        });

        // Mobile companion app (Flutter iOS / Android). Offline writes are replayed safely through the platform `Idempotency-Key` middleware.
        Route::prefix('mobile')->name('mobile.')->group(function (): void {
            Route::get('/bootstrap', MobileBootstrapController::class)->name('bootstrap');
            Route::get('/tenants', MobileTenantController::class)->name('tenants.index');

            Route::get('/devices', [MobileDeviceController::class, 'index'])->name('devices.index');
            Route::post('/devices', [MobileDeviceController::class, 'register'])->name('devices.register');
            Route::put('/devices/current/push-token', [MobileDeviceController::class, 'updatePushToken'])->name('devices.push-token');
            Route::put('/devices/current/biometric', [MobileDeviceController::class, 'updateBiometric'])->name('devices.biometric');
            Route::post('/devices/current/wipe-ack', [MobileDeviceController::class, 'wipeAck'])->name('devices.wipe-ack');
            Route::get('/devices/current/manifest', [MobileDeviceController::class, 'manifest'])->name('devices.manifest');
            Route::put('/devices/current/manifest', [MobileDeviceController::class, 'updateManifest'])->name('devices.manifest.update');
            Route::delete('/devices/{id}', [MobileDeviceController::class, 'revoke'])->name('devices.revoke');
            Route::get('/admin/devices', [MobileDeviceController::class, 'adminIndex'])->name('admin.devices.index');

            Route::get('/approvals', [MobileApprovalController::class, 'inbox'])->name('approvals.inbox');
            Route::post('/approvals/{stepId}/decision', [MobileApprovalController::class, 'decide'])->name('approvals.decide');

            Route::get('/sync', [MobileSyncController::class, 'entities'])->name('sync.entities');
            Route::get('/sync/{entity}', [MobileSyncController::class, 'delta'])->name('sync.delta');

            Route::get('/work-sites', [MobileWorkforceController::class, 'workSites'])->name('work-sites.index');
            Route::post('/work-sites', [MobileWorkforceController::class, 'storeWorkSite'])->name('work-sites.store');
            Route::put('/work-sites/{id}', [MobileWorkforceController::class, 'updateWorkSite'])->name('work-sites.update');
            Route::delete('/work-sites/{id}', [MobileWorkforceController::class, 'destroyWorkSite'])->name('work-sites.destroy');
            Route::get('/shifts', [MobileWorkforceController::class, 'shifts'])->name('shifts.index');
            Route::post('/shifts', [MobileWorkforceController::class, 'storeShift'])->name('shifts.store');
            Route::delete('/shifts/{id}', [MobileWorkforceController::class, 'destroyShift'])->name('shifts.destroy');

            Route::get('/payslips', [MobilePayslipController::class, 'index'])->name('payslips.index');
            Route::get('/payslips/{id}/download', [MobilePayslipController::class, 'download'])->name('payslips.download');
            Route::post('/payslips/{id}/read-receipt', [MobilePayslipController::class, 'readReceipt'])->name('payslips.read-receipt');
            Route::post('/admin/payslips', [MobilePayslipController::class, 'store'])->name('admin.payslips.store');

            Route::post('/receipts/parse', [MobileReceiptController::class, 'parse'])->name('receipts.parse');
        });
        // Look and feel: the branding of the tenant (every member reads, the system module writes) and the interface
        // preferences of the user themselves.
        Route::get('/tenant/branding', [TenantBrandingController::class, 'show'])->name('tenant.branding');
        Route::patch('/tenant/branding', [TenantBrandingController::class, 'update'])->middleware('module.access:system')->name('tenant.branding.update');

        // Privacy & Data Governance Suite (module 096): RoPA, DSAR, consent ledger, 72h breach assistant, retention rules.
        Route::prefix('privacy')->name('privacy.governance.')->middleware('module.access:system')->group(base_path('routes/privacy_governance.php'));

        Route::prefix('settings')->name('settings.')->group(function (): void {
            // Every member reads the company profile, its preferences and branches: the clients need them on every page.
            Route::get('/tenant', [SettingsController::class, 'tenant'])->name('tenant');
            Route::get('/preferences', [TenantPreferencesController::class, 'index'])->name('preferences');
            Route::get('/branches', [SettingsController::class, 'branches'])->name('branches');
            Route::get('/document-quota', [DocumentQuotaController::class, 'usage'])->name('document-quota');

            // Probative audit ledger (Mod 005): gated by AuditPolicy (owner, admin, external auditor, DPO), not by a module, and
            // append only: every attempt to edit or delete an entry is answered with 405.
            Route::prefix('audit-logs')->name('audit-logs.')->group(function (): void {
                Route::get('/', [AuditLedgerController::class, 'index'])->name('index');
                Route::get('/integrity', [AuditLedgerController::class, 'integrity'])->name('integrity');
                Route::post('/integrity/verify', [AuditLedgerController::class, 'verify'])->middleware('throttle:10,1')->name('integrity.verify');
                Route::get('/archive', [AuditLedgerController::class, 'archive'])->name('archive');
                Route::post('/exports', [AuditLedgerExportController::class, 'store'])->middleware('throttle:10,1')->name('exports.store');
                Route::get('/exports/{id}', [AuditLedgerExportController::class, 'show'])->whereUuid('id')->name('exports.show');
                Route::get('/exports/{id}/download', [AuditLedgerExportController::class, 'download'])->whereUuid('id')->middleware('throttle:20,1')->name('exports.download');
                Route::match(['PUT', 'PATCH', 'DELETE', 'POST'], '/{entry}', [AuditLedgerController::class, 'rejectMutation'])->name('reject-mutation');
            });

            Route::middleware('module.access:system')->group(function (): void {
                Route::put('/preferences/{group}', [TenantPreferencesController::class, 'update'])->name('preferences.update');
                Route::put('/tenant', [SettingsController::class, 'updateTenant'])->name('tenant.update');
                // Exchange rates are central data shared by every tenant: only a platform administrator may write them.
                Route::post('/exchange-rates/sync', [SettingsController::class, 'syncExchangeRates'])->middleware('platform.admin')->name('exchange-rates.sync');
                Route::get('/users', [SettingsController::class, 'users'])->name('users');
                Route::post('/users', [TenantMemberController::class, 'store'])->middleware('throttle:sensitive-system')->name('users.store');
                Route::put('/users/{userId}', [TenantMemberController::class, 'update'])->whereUuid('userId')->middleware('throttle:sensitive-system')->name('users.update');
                Route::delete('/users/{userId}', [TenantMemberController::class, 'destroy'])->whereUuid('userId')->middleware('throttle:sensitive-system')->name('users.destroy');
                Route::post('/users/{userId}/suspend', [MemberLifecycleController::class, 'suspend'])->whereUuid('userId')->middleware('throttle:sensitive-system')->name('users.suspend');
                Route::post('/users/{userId}/reactivate', [MemberLifecycleController::class, 'reactivate'])->whereUuid('userId')->middleware('throttle:sensitive-system')->name('users.reactivate');
                Route::post('/users/import', [MemberLifecycleController::class, 'import'])->middleware('throttle:sensitive-system')->name('users.import');

                Route::get('/invitations', [InvitationController::class, 'index'])->name('invitations.index');
                Route::post('/invitations', [InvitationController::class, 'store'])->middleware('throttle:sensitive-system')->name('invitations.store');
                Route::post('/invitations/{id}/resend', [InvitationController::class, 'resend'])->whereUuid('id')->middleware('throttle:sensitive-system')->name('invitations.resend');
                Route::delete('/invitations/{id}', [InvitationController::class, 'destroy'])->whereUuid('id')->name('invitations.destroy');

                // Custom roles, teams, delegations, plan limits and the history of access changes.
                Route::prefix('access')->name('access.')->group(function (): void {
                    Route::get('/roles', [AccessRoleController::class, 'index'])->name('roles.index');
                    Route::post('/roles', [AccessRoleController::class, 'store'])->name('roles.store');
                    Route::put('/roles/{id}', [AccessRoleController::class, 'update'])->whereUuid('id')->name('roles.update');
                    Route::delete('/roles/{id}', [AccessRoleController::class, 'destroy'])->whereUuid('id')->name('roles.destroy');
                    Route::get('/matrix', [AccessRoleController::class, 'matrix'])->name('matrix');

                    Route::get('/teams', [AccessTeamController::class, 'index'])->name('teams.index');
                    Route::post('/teams', [AccessTeamController::class, 'store'])->name('teams.store');
                    Route::put('/teams/{id}', [AccessTeamController::class, 'update'])->whereUuid('id')->name('teams.update');
                    Route::put('/teams/{id}/members', [AccessTeamController::class, 'members'])->whereUuid('id')->name('teams.members');
                    Route::delete('/teams/{id}', [AccessTeamController::class, 'destroy'])->whereUuid('id')->name('teams.destroy');

                    Route::get('/delegations', [AccessDelegationController::class, 'index'])->name('delegations.index');
                    Route::post('/delegations', [AccessDelegationController::class, 'store'])->name('delegations.store');
                    Route::delete('/delegations/{id}', [AccessDelegationController::class, 'destroy'])->whereUuid('id')->name('delegations.destroy');

                    Route::get('/limits', [AccessOverviewController::class, 'limits'])->name('limits');
                    Route::get('/audit', [AccessOverviewController::class, 'audit'])->name('audit');
                });
                Route::get('/access-options', [TenantMemberController::class, 'options'])->name('access-options');
                Route::get('/security/two-factor', [TwoFactorController::class, 'policy'])->name('security.two-factor');
                Route::put('/security/two-factor', [TwoFactorController::class, 'updatePolicy'])->name('security.two-factor.update');
                Route::post('/users/{userId}/two-factor/reset', [TwoFactorController::class, 'resetMember'])->whereUuid('userId')->name('users.two-factor.reset');
                Route::post('/users/{userId}/unlock', [MemberUnlockController::class, 'unlock'])->whereUuid('userId')->middleware('throttle:sensitive-system')->name('users.unlock');

                // GDPR (EU 2016/679) & Swiss nLPD (RS 235.1) Compliance
                Route::prefix('privacy')->name('privacy.')->group(function (): void {
                    Route::get('/processing-activities', [PrivacyComplianceController::class, 'processingActivities'])->name('processing-activities.index');
                    Route::post('/processing-activities', [PrivacyComplianceController::class, 'storeProcessingActivity'])->name('processing-activities.store');
                    Route::get('/subprocessors', [PrivacyComplianceController::class, 'subprocessors'])->name('subprocessors.index');
                    Route::post('/subprocessors', [PrivacyComplianceController::class, 'storeSubprocessor'])->name('subprocessors.store');
                    Route::get('/data-subject-requests', [PrivacyComplianceController::class, 'dataSubjectRequests'])->name('dsr.index');
                    Route::post('/data-subject-requests', [PrivacyComplianceController::class, 'storeDataSubjectRequest'])->name('dsr.store');
                    Route::post('/data-subject-requests/{id}/execute-erasure', [PrivacyComplianceController::class, 'executeErasure'])
                        ->middleware('privacy.sensitive.log:gdpr_exports')
                        ->whereUuid('id')
                        ->name('dsr.execute-erasure');
                    Route::get('/portability/{subjectType}/{subjectId}', [PrivacyComplianceController::class, 'exportSubjectDossier'])
                        ->middleware(['privacy.sensitive.log:gdpr_exports', 'audit.access:DataSubjectDossier,EXPORTED,portability,subjectId'])
                        ->whereUuid('subjectId')
                        ->name('portability.export');
                    Route::get('/breaches', [PrivacyComplianceController::class, 'breaches'])->name('breaches.index');
                    Route::post('/breaches', [PrivacyComplianceController::class, 'storeBreach'])->name('breaches.store');
                    Route::get('/sensitive-access-logs', [PrivacyComplianceController::class, 'sensitiveAccessLogs'])->name('sensitive-access-logs.index');
                    require base_path('routes/privacy_operations.php');
                });
            });

            Route::middleware('module.access:integrations')->group(function (): void {
                Route::get('/document-templates', [DocumentTemplateController::class, 'index'])->name('document-templates.index');
                Route::put('/document-templates/{type}', [DocumentTemplateController::class, 'update'])->name('document-templates.update');
                Route::delete('/document-templates/{type}', [DocumentTemplateController::class, 'destroy'])->name('document-templates.destroy');
            });
        });

        // Scheduled ERP Daily Reports & User Notification Preferences (Issue #245)
        Route::get('/notification-preferences', [NotificationPreferenceController::class, 'show'])->name('notification-preferences.show');
        Route::put('/notification-preferences', [NotificationPreferenceController::class, 'update'])->name('notification-preferences.update');

        Route::prefix('reports/daily-summary')->name('reports.daily-summary.')->group(function (): void {
            Route::get('/preview', [DailySummaryReportController::class, 'preview'])->name('preview');
            Route::post('/send-test', [DailySummaryReportController::class, 'sendTest'])->name('send-test');
            Route::post('/send-now', [DailySummaryReportController::class, 'sendNow'])->name('send-now');
            Route::get('/audit-logs', [DailySummaryReportController::class, 'auditLogs'])->name('audit-logs');
        });

        Route::get('/tenant-report-settings', [TenantReportSettingController::class, 'show'])->name('tenant-report-settings.show');
        Route::middleware('module.access:system')->group(function (): void {
            Route::put('/tenant-report-settings', [TenantReportSettingController::class, 'update'])->name('tenant-report-settings.update');
            Route::get('/email-blacklist', [EmailBlacklistController::class, 'index'])->name('email-blacklist.index');
            Route::post('/email-blacklist', [EmailBlacklistController::class, 'store'])->name('email-blacklist.store');
            Route::delete('/email-blacklist/{id}', [EmailBlacklistController::class, 'destroy'])->whereUuid('id')->name('email-blacklist.destroy');
        });
    });
});

require __DIR__.'/hcm_dossier.php';
