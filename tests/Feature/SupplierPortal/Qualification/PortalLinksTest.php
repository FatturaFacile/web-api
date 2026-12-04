<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Mail;
use Modules\SupplierPortal\Mail\SupplierPortalAccessMail;

require_once __DIR__.'/Support/QualificationHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    $this->withoutMiddleware(ThrottleRequests::class);
    config(['supplier_portal.portal_url' => 'https://app.example.test/supplier-area']);
    $this->tenant = sqTenant();
    $this->buyer = sqMember($this->tenant, 'purchasing');
});

afterEach(fn () => app(TenantContext::class)->clear());

test('the default portal address is the supplier area of the web app, not the staff back office', function (): void {
    $config = require dirname(__DIR__, 4).'/config/supplier_portal.php';

    expect($config['portal_url'])->toEndWith('/supplier-area')->not->toContain('supplier-portal');
});

test('the invitation mail links to the login page of the supplier area with the personal token', function (): void {
    $supplier = sqSupplier($this->tenant);

    sqAct($this->buyer, $this->tenant)->postJson('/api/v1/supplier-portal/onboardings', ['supplier_id' => $supplier->id, 'country' => 'IT', 'invitation_email' => 'referente@fornitore.example'])->assertCreated();

    $mail = Mail::sent(SupplierPortalAccessMail::class)->sole();
    expect($mail->link)->toBe('https://app.example.test/supplier-area/login?token='.$mail->token);
});

test('the magic link mail links to the magic landing page of the supplier area', function (): void {
    $supplier = sqSupplier($this->tenant);

    sqAct($this->buyer, $this->tenant)->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $supplier->id, 'purpose' => 'login', 'email' => 'referente@fornitore.example'])->assertCreated();

    $mail = Mail::sent(SupplierPortalAccessMail::class)->sole();
    expect($mail->link)->toBe('https://app.example.test/supplier-area/magic?'.http_build_query(['magic' => $mail->token, 'purpose' => 'login']));
});

test('the invitation and the magic link mails are sent in the language of the supplier', function (): void {
    $supplier = sqSupplier($this->tenant, [], 'DE');
    expect(Contact::query()->withoutGlobalScopes()->find($supplier->contact_id)->country)->toBe('DE');

    sqAct($this->buyer, $this->tenant)->postJson('/api/v1/supplier-portal/onboardings', ['supplier_id' => $supplier->id, 'country' => 'DE', 'invitation_email' => 'kontakt@lieferant.example'])->assertCreated();
    $this->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $supplier->id, 'purpose' => 'login', 'email' => 'kontakt@lieferant.example'])->assertCreated();

    $mails = Mail::sent(SupplierPortalAccessMail::class);
    expect($mails)->toHaveCount(2);
    foreach ($mails as $mail) {
        expect($mail->locale)->toBe('de');
    }
});

test('the extended RFQ deadline mail points to the RFQ list of the supplier area', function (): void {
    $source = (string) file_get_contents(dirname(__DIR__, 4).'/app/Application/Procurement/Rfq/Handlers/ExtendRfqDeadlineHandler.php');

    expect($source)->toContain("'/supplier-area/rfqs'")->not->toContain("'/supplier-portal'");
});
