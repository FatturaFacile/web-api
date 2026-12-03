<?php

declare(strict_types=1);

use App\Domain\Procurement\Rfq\Models\RequestForQuotation;
use App\Infrastructure\Procurement\Rfq\Services\RfqAttachmentStorageService;
use App\Models\Contact;
use App\Models\PassiveInvoice;
use App\Models\SupplierPayment;
use App\Services\Portal\PortalTokenService;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Inventory\Models\StockLot;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\RfqService;
use Modules\SupplierPortal\Mail\SupplierPortalAccessMail;
use Modules\SupplierPortal\Models\SupplierActivityLog;
use Modules\SupplierPortal\Models\SupplierPortalAttachment;

require_once __DIR__.'/../Procurement/ProcurementEnterpriseFixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->tenant = procTenant('Portale Fornitori Alfa');
    $this->otherTenant = procTenant('Portale Fornitori Beta');
    $this->buyer = procMember($this->tenant, 'admin');
    $this->receiver = procMember($this->tenant, 'procurement_manager');
    procActAs($this->buyer, $this->tenant);
    $this->supplierId = procSupplier('Fornitore Portale');
    $this->otherSupplierId = procSupplier('Altro Fornitore');
    $this->stock = procStockedCatalog($this->tenant, $this->supplierId, 'PORTAL-1', 'lot');
    $this->otherStock = procStockedCatalog($this->tenant, $this->otherSupplierId, 'PORTAL-2');
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * A session token of the supplier portal for the supplier.
 */
function s50Token(string $supplierId): string
{
    return app(TenantContext::class)->runWithTenant(test()->tenant, static fn (): string => app(PortalTokenService::class)->createToken(
        Contact::query()->findOrFail($supplierId),
        'supplier_portal',
        Supplier::query()->findOrFail($supplierId),
        now()->addDay(),
    )['token']);
}

function s50Portal(string $token): mixed
{
    test()->flushHeaders();

    return test()->withHeader('X-Supplier-Token', $token)->withHeader('User-Agent', 'Mod050Test/1.0');
}

function s50Buyer(object $user): void
{
    test()->flushHeaders();
    procActAs($user, test()->tenant);
}

/**
 * An order sent to the supplier (the buyer approved it and dispatched it).
 */
function s50SentOrder(string $supplierId, string $catalogId, string $quantity = '10', string $price = '5'): string
{
    s50Buyer(test()->buyer);
    $order = procOrder($supplierId, [['quantity_ordered' => $quantity, 'unit_price' => $price, 'supplier_catalog_id' => $catalogId, 'tax_rate' => '22']]);
    test()->postJson("/api/v1/procurement/purchase-orders/{$order}/submit-approval")->assertOk()->assertJsonPath('status', 'approved');
    PurchaseOrder::query()->whereKey($order)->update(['status' => 'sent']);

    return $order;
}

function s50LineId(string $orderId): string
{
    return (string) PurchaseOrder::query()->findOrFail($orderId)->lines()->sole()->id;
}

/**
 * @return list<string>
 */
function s50Actions(string $supplierId): array
{
    return SupplierActivityLog::query()->withoutGlobalScopes()->where('supplier_id', $supplierId)->orderBy('created_at')->pluck('action')->all();
}

test('a buyer sends a scoped single-use magic link that is exchanged for a session landing on the order', function (): void {
    $order = s50SentOrder($this->supplierId, $this->stock['catalog_id']);

    $link = $this->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $this->supplierId, 'purpose' => 'purchase_order', 'subject_id' => $order, 'email' => 'fornitore@example.it'])
        ->assertCreated()->assertJsonPath('data.purpose', 'purchase_order')->assertJsonPath('data.is_usable', true)->json('data');
    Mail::assertSent(SupplierPortalAccessMail::class, fn (SupplierPortalAccessMail $mail): bool => $mail->hasTo('fornitore@example.it'));
    $token = Mail::sent(SupplierPortalAccessMail::class)->last()->token;
    expect(json_encode($link))->not->toContain($token);

    // the link itself is not a session
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertUnauthorized();

    test()->flushHeaders();
    $session = $this->postJson('/api/v1/supplier-self-service/auth/exchange', ['token' => $token])
        ->assertOk()->assertJsonPath('data.purpose', 'purchase_order')->assertJsonPath('data.subject_id', $order)->json('data');

    s50Portal($session['token'])->getJson("/api/v1/supplier-self-service/purchase-orders/{$order}")->assertOk();

    // single use
    test()->flushHeaders();
    $this->postJson('/api/v1/supplier-self-service/auth/exchange', ['token' => $token])->assertStatus(410);
    // a session token is not a link
    $this->postJson('/api/v1/supplier-self-service/auth/exchange', ['token' => $session['token']])->assertNotFound();

    expect(s50Actions($this->supplierId))->toContain('magic_link_redeemed')->toContain('login');
});

test('magic links are limited to the supplier\'s own records, expire and can be revoked', function (): void {
    $foreign = s50SentOrder($this->otherSupplierId, $this->otherStock['catalog_id']);

    $this->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $this->supplierId, 'purpose' => 'purchase_order', 'subject_id' => $foreign, 'email' => 'a@example.it'])->assertUnprocessable();
    $this->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $this->supplierId, 'purpose' => 'rfq', 'email' => 'a@example.it'])->assertUnprocessable();
    $this->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $this->supplierId, 'purpose' => 'rfq', 'subject_id' => $foreign, 'email' => 'a@example.it'])->assertUnprocessable();

    $this->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $this->supplierId, 'purpose' => 'login', 'email' => 'a@example.it'])->assertCreated();
    $expired = Mail::sent(SupplierPortalAccessMail::class)->last()->token;
    $this->travel(5)->days();
    test()->flushHeaders();
    $this->postJson('/api/v1/supplier-self-service/auth/exchange', ['token' => $expired])->assertStatus(410);
    $this->travelBack();

    s50Buyer($this->buyer);
    $id = $this->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $this->supplierId, 'purpose' => 'login', 'email' => 'a@example.it'])->assertCreated()->json('data.id');
    $token = Mail::sent(SupplierPortalAccessMail::class)->last()->token;
    $this->postJson("/api/v1/supplier-portal/magic-links/{$id}/revoke")->assertOk()->assertJsonPath('data.is_usable', false);
    test()->flushHeaders();
    $this->postJson('/api/v1/supplier-self-service/auth/exchange', ['token' => $token])->assertStatus(410);

    s50Buyer(procMember($this->tenant, 'member'));
    $this->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $this->supplierId, 'purpose' => 'login'])->assertForbidden();
});

test('a supplier accepts an order in one click and the order becomes confirmed', function (): void {
    $order = s50SentOrder($this->supplierId, $this->stock['catalog_id']);
    $token = s50Token($this->supplierId);

    $list = s50Portal($token)->getJson('/api/v1/supplier-self-service/purchase-orders')->assertOk()->json('data');
    expect($list[0]['confirmation_state'])->toBe('awaiting_confirmation');
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertOk()->assertJsonPath('data.orders_to_confirm', 1);

    s50Portal(s50Token($this->otherSupplierId))->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/accept")->assertNotFound();

    s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/accept", ['confirmation_number' => 'AB-77'])
        ->assertOk()->assertJsonPath('data.status', 'confirmed')->assertJsonPath('data.confirmation_state', 'confirmed')->assertJsonPath('data.supplier_confirmation_number', 'AB-77');
    expect(PurchaseOrder::query()->findOrFail($order)->status)->toBe('confirmed');

    s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/accept")->assertUnprocessable();
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertOk()->assertJsonPath('data.orders_to_confirm', 0);

    $log = SupplierActivityLog::query()->withoutGlobalScopes()->where('action', 'purchase_order_accepted')->firstOrFail();
    expect($log->diff['status'])->toBe(['from' => 'sent', 'to' => 'confirmed'])
        ->and($log->user_agent)->toBe('Mod050Test/1.0')
        ->and($log->ip_address)->not->toBeNull()
        ->and($log->supplier_id)->toBe($this->supplierId);
});

test('a counter-proposal goes to the buyer, who approves it and the order is confirmed with the proposed values', function (): void {
    $order = s50SentOrder($this->supplierId, $this->stock['catalog_id']);
    $line = s50LineId($order);
    $token = s50Token($this->supplierId);
    $date = now()->addDays(20)->toDateString();

    s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/amendments", ['reason' => 'availability'])->assertUnprocessable();
    s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/amendments", ['reason' => 'quantity', 'lines' => [['purchase_order_line_id' => (string) Str::uuid(), 'proposed_quantity' => 3]]])->assertUnprocessable();

    $amendment = s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/amendments", [
        'reason' => 'availability',
        'supplier_note' => 'Raw material shortage',
        'proposed_delivery_date' => $date,
        'lines' => [['purchase_order_line_id' => $line, 'proposed_quantity' => 8, 'proposed_unit_price' => '5.50', 'proposed_delivery_date' => $date]],
    ])->assertCreated()->assertJsonPath('data.status', 'pending')->json('data');

    s50Portal($token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$order}")->assertOk()->assertJsonPath('data.confirmation_state', 'amendment_pending');
    s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/accept")->assertUnprocessable();
    s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/amendments", ['reason' => 'price', 'price_adjustment_note' => 'x'])->assertUnprocessable();
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertOk()->assertJsonPath('data.amendments_pending', 1);

    s50Buyer(procMember($this->tenant, 'purchasing'));
    $this->getJson('/api/v1/supplier-portal/po-amendments?status=pending')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson("/api/v1/supplier-portal/po-amendments/{$amendment['id']}/approve")->assertForbidden();

    s50Buyer($this->buyer);
    $this->postJson("/api/v1/supplier-portal/po-amendments/{$amendment['id']}/approve", ['note' => 'OK for the later date'])->assertOk()->assertJsonPath('data.status', 'approved');
    $this->postJson("/api/v1/supplier-portal/po-amendments/{$amendment['id']}/approve")->assertUnprocessable();

    expect(PurchaseOrder::query()->findOrFail($order)->status)->toBe('confirmed')
        ->and((float) PurchaseOrder::query()->findOrFail($order)->lines()->sole()->quantity_confirmed)->toBe(8.0);
    s50Portal($token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$order}/amendments")->assertOk()->assertJsonPath('data.0.status', 'approved');

    expect(SupplierActivityLog::query()->withoutGlobalScopes()->where('action', 'purchase_order_amendment_approved')->where('actor_type', 'buyer')->exists())->toBeTrue();

    // other company: nothing visible
    $stranger = procMember($this->otherTenant, 'admin');
    test()->flushHeaders();
    procActAs($stranger, $this->otherTenant);
    $this->getJson('/api/v1/supplier-portal/po-amendments')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson("/api/v1/supplier-portal/po-amendments/{$amendment['id']}")->assertNotFound();
});

test('a refused counter-proposal leaves the order open for acceptance and a proposal can be withdrawn', function (): void {
    $order = s50SentOrder($this->supplierId, $this->stock['catalog_id']);
    $token = s50Token($this->supplierId);

    $first = s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/amendments", ['reason' => 'delivery_date', 'proposed_delivery_date' => now()->addDays(30)->toDateString()])->assertCreated()->json('data.id');
    s50Portal($token)->postJson("/api/v1/supplier-self-service/amendments/{$first}/withdraw")->assertOk()->assertJsonPath('data.status', 'withdrawn');
    s50Portal($token)->postJson("/api/v1/supplier-self-service/amendments/{$first}/withdraw")->assertUnprocessable();
    s50Portal(s50Token($this->otherSupplierId))->postJson("/api/v1/supplier-self-service/amendments/{$first}/withdraw")->assertNotFound();

    $second = s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/amendments", ['reason' => 'price', 'price_adjustment_note' => '+3% raw material'])->assertCreated()->json('data.id');

    s50Buyer($this->buyer);
    $this->postJson("/api/v1/supplier-portal/po-amendments/{$second}/reject")->assertUnprocessable()->assertJsonValidationErrors('note');
    $this->postJson("/api/v1/supplier-portal/po-amendments/{$second}/reject", ['note' => 'Price is fixed by the framework agreement'])->assertOk()->assertJsonPath('data.status', 'rejected');
    expect(PurchaseOrder::query()->findOrFail($order)->status)->toBe('sent');

    s50Portal($token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$order}")->assertOk()->assertJsonPath('data.confirmation_state', 'amendment_rejected');
    s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/accept")->assertOk()->assertJsonPath('data.status', 'confirmed');
});

test('an advance shipping notice is checked against the confirmed orders and the warehouse receives against it', function (): void {
    $order = s50SentOrder($this->supplierId, $this->stock['catalog_id']);
    $line = s50LineId($order);
    $token = s50Token($this->supplierId);
    $notice = [
        'purchase_order_ids' => [$order],
        'carrier_name' => 'DHL Freight',
        'tracking_number' => 'TRK-1',
        'waybill_number' => 'LV-2027-1',
        'shipped_at' => now()->toDateString(),
        'estimated_arrival_date' => now()->addDays(3)->toDateString(),
        'package_count' => 2,
        'gross_weight_kg' => '12.5',
        'length_cm' => '60', 'width_cm' => '40', 'height_cm' => '30',
        'submit' => true,
        'lines' => [['purchase_order_line_id' => $line, 'quantity_shipped' => '6', 'batch_number' => 'LOT-A', 'expiry_date' => now()->addYear()->toDateString()]],
    ];

    // not confirmed yet
    s50Portal($token)->postJson('/api/v1/supplier-self-service/asns', $notice)->assertUnprocessable();
    s50Portal($token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order}/accept")->assertOk();

    s50Portal(s50Token($this->otherSupplierId))->postJson('/api/v1/supplier-self-service/asns', $notice)->assertUnprocessable();
    s50Portal($token)->postJson('/api/v1/supplier-self-service/asns', [...$notice, 'carrier_name' => null])->assertUnprocessable();
    s50Portal($token)->postJson('/api/v1/supplier-self-service/asns', [...$notice, 'lines' => [['purchase_order_line_id' => $line, 'quantity_shipped' => '11']]])->assertUnprocessable();

    $asn = s50Portal($token)->postJson('/api/v1/supplier-self-service/asns', $notice)->assertCreated()->assertJsonPath('data.status', 'submitted')->json('data');
    expect($asn['asn_number'])->toStartWith('ASN-')->and($asn['lines'][0]['batch_number'])->toBe('LOT-A');

    // 6 are on their way: 5 more would exceed the open quantity of 10
    s50Portal($token)->postJson('/api/v1/supplier-self-service/asns', [...$notice, 'submit' => false, 'lines' => [['purchase_order_line_id' => $line, 'quantity_shipped' => '5']]])->assertUnprocessable();
    $draft = s50Portal($token)->postJson('/api/v1/supplier-self-service/asns', [...$notice, 'submit' => false, 'lines' => [['purchase_order_line_id' => $line, 'quantity_shipped' => '4', 'batch_number' => 'LOT-B']]])
        ->assertCreated()->assertJsonPath('data.status', 'draft')->json('data.id');
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertOk()->assertJsonPath('data.asns_in_transit', 1);

    s50Portal(s50Token($this->otherSupplierId))->getJson("/api/v1/supplier-self-service/asns/{$asn['id']}")->assertNotFound();
    s50Portal($token)->postJson("/api/v1/supplier-self-service/asns/{$draft}/submit")->assertOk()->assertJsonPath('data.status', 'submitted');
    s50Portal($token)->postJson("/api/v1/supplier-self-service/asns/{$draft}/cancel")->assertOk()->assertJsonPath('data.status', 'cancelled');

    // the warehouse
    s50Buyer(procMember($this->tenant, 'purchasing'));
    $this->getJson('/api/v1/supplier-portal/asns?status=submitted')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson("/api/v1/supplier-portal/asns/{$asn['id']}/receive", ['warehouse_id' => $this->stock['warehouse']->id])->assertForbidden();

    s50Buyer($this->receiver);
    $received = $this->postJson("/api/v1/supplier-portal/asns/{$asn['id']}/receive", ['warehouse_id' => $this->stock['warehouse']->id, 'received_date' => now()->toDateString()])
        ->assertOk()->assertJsonPath('data.status', 'received')->json('data');
    expect($received['purchase_receipt_ids'])->toHaveCount(1)
        ->and(PurchaseOrder::query()->findOrFail($order)->status)->toBe('partially_received')
        ->and(StockLot::query()->where('stock_item_id', $this->stock['item']->id)->value('lot_number'))->toBe('LOT-A');
    $this->postJson("/api/v1/supplier-portal/asns/{$asn['id']}/receive")->assertUnprocessable();

    s50Portal($token)->postJson("/api/v1/supplier-self-service/asns/{$asn['id']}/cancel")->assertUnprocessable();
    expect(s50Actions($this->supplierId))->toContain('asn_submitted')->toContain('asn_drafted')->toContain('asn_cancelled');
});

test('a supplier sends an invoice and follows it to the payment', function (): void {
    $order = s50SentOrder($this->supplierId, $this->stock['catalog_id']);
    $foreign = s50SentOrder($this->otherSupplierId, $this->otherStock['catalog_id']);
    $token = s50Token($this->supplierId);
    $data = ['invoice_number' => 'F-100', 'date' => now()->toDateString(), 'due_date' => now()->addDays(30)->toDateString(), 'total_net' => '100', 'total_tax' => '22', 'total_amount' => '122', 'purchase_order_id' => $order];
    $accept = ['Accept' => 'application/json'];

    s50Portal($token)->post('/api/v1/supplier-self-service/invoices', [...$data, 'purchase_order_id' => $foreign, 'file' => UploadedFile::fake()->create('f.pdf', 20, 'application/pdf')], $accept)->assertUnprocessable();
    s50Portal($token)->post('/api/v1/supplier-self-service/invoices', [...$data, 'file' => UploadedFile::fake()->create('f.exe', 20)], $accept)->assertUnprocessable();
    s50Portal($token)->post('/api/v1/supplier-self-service/invoices', [...$data, 'file' => UploadedFile::fake()->createWithContent('f.xml', '<?xml version="1.0"?><broken>')], $accept)->assertUnprocessable();

    $created = s50Portal($token)->post('/api/v1/supplier-self-service/invoices', [...$data, 'file' => UploadedFile::fake()->create('f.pdf', 20, 'application/pdf')], $accept)
        ->assertCreated()->assertJsonPath('data.processing_status', 'received')->assertJsonPath('data.payment_status', 'unpaid')->assertJsonPath('data.timeline.0.step', 'received')->json('data');
    s50Portal($token)->post('/api/v1/supplier-self-service/invoices', [...$data, 'file' => UploadedFile::fake()->create('f.pdf', 20, 'application/pdf')], $accept)->assertUnprocessable();

    $attachment = SupplierPortalAttachment::query()->withoutGlobalScopes()->where('owner_id', $created['id'])->firstOrFail();
    expect(Storage::disk('local')->exists($attachment->path))->toBeTrue()->and($attachment->sha256)->toHaveLength(64);

    $xml = s50Portal($token)->post('/api/v1/supplier-self-service/invoices', [...$data, 'invoice_number' => 'F-101', 'file' => UploadedFile::fake()->createWithContent('f.xml', '<?xml version="1.0"?><FatturaElettronica/>')], $accept)->assertCreated()->json('data.id');
    expect(PassiveInvoice::query()->findOrFail($xml)->xml_payload)->toContain('FatturaElettronica');

    PassiveInvoice::query()->whereKey($created['id'])->update(['approval_status' => 'approved']);
    s50Portal($token)->getJson("/api/v1/supplier-self-service/invoices/{$created['id']}")->assertOk()->assertJsonPath('data.processing_status', 'approved')->assertJsonPath('data.timeline.2.reached', true)->assertJsonPath('data.timeline.3.reached', false);

    SupplierPayment::query()->create(['tenant_id' => $this->tenant->id, 'passive_invoice_id' => $created['id'], 'amount' => '122.00', 'currency' => 'EUR', 'paid_at' => now()->toDateString(), 'type' => 'payment', 'reference' => 'BONIFICO-9']);
    PassiveInvoice::query()->whereKey($created['id'])->update(['payment_status' => 'paid', 'total_paid' => '122.00']);
    s50Portal($token)->getJson("/api/v1/supplier-self-service/invoices/{$created['id']}")->assertOk()
        ->assertJsonPath('data.timeline.3.reached', true)->assertJsonPath('data.payments.0.payment_reference', 'BONIFICO-9')->assertJsonPath('data.payments.0.value_date', now()->toDateString());

    s50Portal(s50Token($this->otherSupplierId))->getJson("/api/v1/supplier-self-service/invoices/{$created['id']}")->assertNotFound();
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertOk()->assertJsonPath('data.invoices.by_payment_status.paid', 1)->assertJsonPath('data.invoices.total', 2);
    expect(s50Actions($this->supplierId))->toContain('invoice_submitted');
});

test('the compliance matrix follows the documents from missing to valid and expiring', function (): void {
    $this->postJson('/api/v1/supplier-portal/document-requirements/seed-defaults')->assertOk();
    $this->postJson('/api/v1/supplier-portal/onboardings', ['supplier_id' => $this->supplierId, 'country' => 'IT', 'invitation_email' => 'forn@example.it'])->assertCreated();
    $token = Mail::sent(SupplierPortalAccessMail::class)->last()->token;
    s50Portal($token)->postJson('/api/v1/supplier-self-service/registration', ['legal_name' => 'Fornitore Spa', 'country' => 'IT', 'vat_number' => '00743110157', 'address_line' => 'Via Roma 1', 'postal_code' => '20100', 'city' => 'Milano', 'contact_name' => 'Giulia Bianchi', 'contact_email' => 'giulia@fornitore.it'])->assertOk();

    $matrix = collect(s50Portal($token)->getJson('/api/v1/supplier-self-service/compliance')->assertOk()->json('data'))->keyBy('code');
    expect($matrix['DURC']['state'])->toBe('missing')->and($matrix->keys()->all())->toContain('NDA', 'ISO_9001', 'INSURANCE_RC');
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertOk()->assertJsonPath('data.compliance.missing', 3);

    $upload = static fn (string $code, string $expires) => s50Portal($token)->post('/api/v1/supplier-self-service/documents', [
        'requirement_id' => $matrix[$code]['requirement_id'],
        'reference' => $code.'-77',
        'issued_at' => now()->subDays(5)->toDateString(),
        'expires_at' => $expires,
        'file' => UploadedFile::fake()->create(strtolower($code).'.pdf', 20, 'application/pdf'),
    ], ['Accept' => 'application/json'])->assertCreated()->json('data.id');

    $durc = $upload('DURC', now()->addDays(20)->toDateString());
    $iso = $upload('ISO_9001', now()->addYear()->toDateString());
    $row = collect(s50Portal($token)->getJson('/api/v1/supplier-self-service/compliance')->json('data'))->keyBy('code');
    expect($row['DURC']['state'])->toBe('pending_verification')->and($row['DURC']['document_number'])->toBe('DURC-77');

    s50Buyer($this->buyer);
    foreach ([$durc, $iso] as $id) {
        $this->postJson("/api/v1/supplier-portal/documents/{$id}/accept")->assertOk();
    }
    $row = collect(s50Portal($token)->getJson('/api/v1/supplier-self-service/compliance')->json('data'))->keyBy('code');
    expect($row['DURC']['state'])->toBe('expiring')->and($row['DURC']['days_to_expiry'])->toBe(20)->and($row['ISO_9001']['state'])->toBe('valid');
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertOk()->assertJsonPath('data.compliance.expiring', 1);
});

test('company data changes wait for the buyer and the audit log keeps the values before and after', function (): void {
    $token = s50Token($this->supplierId);
    $current = s50Portal($token)->getJson('/api/v1/supplier-self-service/profile')->assertOk()->json('data');

    s50Portal($token)->postJson('/api/v1/supplier-self-service/profile-changes', [])->assertUnprocessable();
    s50Portal($token)->postJson('/api/v1/supplier-self-service/profile-changes', ['company_name' => $current['company_name']])->assertUnprocessable();
    $change = s50Portal($token)->postJson('/api/v1/supplier-self-service/profile-changes', ['email' => 'nuovo@fornitore.it', 'phone' => '+39 02 123456', 'reason' => 'New office'])
        ->assertCreated()->assertJsonPath('data.status', 'pending')->json('data');
    s50Portal($token)->postJson('/api/v1/supplier-self-service/profile-changes', ['phone' => '+39 02 999999'])->assertUnprocessable();
    expect(Contact::query()->findOrFail($this->supplierId)->email)->not->toBe('nuovo@fornitore.it');
    s50Portal(s50Token($this->otherSupplierId))->getJson('/api/v1/supplier-self-service/profile-changes')->assertOk()->assertJsonCount(0, 'data');

    s50Buyer($this->buyer);
    $this->getJson('/api/v1/supplier-portal/profile-changes?status=pending')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson("/api/v1/supplier-portal/profile-changes/{$change['id']}/approve")->assertOk()->assertJsonPath('data.status', 'approved');
    expect(Contact::query()->findOrFail($this->supplierId)->email)->toBe('nuovo@fornitore.it');
    $this->postJson("/api/v1/supplier-portal/profile-changes/{$change['id']}/approve")->assertUnprocessable();

    $second = s50Portal($token)->postJson('/api/v1/supplier-self-service/profile-changes', ['phone' => '+39 02 999999'])->assertCreated()->json('data.id');
    s50Buyer($this->buyer);
    $this->postJson("/api/v1/supplier-portal/profile-changes/{$second}/reject")->assertUnprocessable();
    $this->postJson("/api/v1/supplier-portal/profile-changes/{$second}/reject", ['note' => 'Not verifiable'])->assertOk()->assertJsonPath('data.status', 'rejected');
    expect(Contact::query()->findOrFail($this->supplierId)->phone)->toBe('+39 02 123456');

    $entries = $this->getJson("/api/v1/supplier-portal/activity-logs?supplier_id={$this->supplierId}&action=profile_change_requested")->assertOk()->assertJsonCount(2, 'data')->json('data');
    expect(collect($entries)->first(static fn (array $entry): bool => isset($entry['diff']['email']))['diff']['email'])->toBe(['from' => $current['email'], 'to' => 'nuovo@fornitore.it']);
    $this->getJson('/api/v1/supplier-portal/activity-logs?actor_type=buyer')->assertOk()->assertJsonCount(2, 'data');
});

test('a supplier revises a quote with a minimum order quantity and an attachment, and downloads the tender documents', function (): void {
    Supplier::query()->whereKey($this->supplierId)->update(['qualification_status' => 'qualified']);
    Supplier::query()->whereKey($this->otherSupplierId)->update(['qualification_status' => 'qualified']);
    $rfq = app(RfqService::class)->create((string) $this->tenant->id, [
        'title' => 'Bearings',
        'response_deadline' => now()->addDays(10)->toDateString(),
        'supplier_ids' => [$this->supplierId],
        'lines' => [['description' => 'Bearing 6204', 'quantity' => '100']],
    ], null);
    app(RfqService::class)->issue($rfq);
    $line = (string) $rfq->lines()->firstOrFail()->id;
    $token = s50Token($this->supplierId);
    $accept = ['Accept' => 'application/json'];

    app(RfqAttachmentStorageService::class)->storeRfqAttachment(RequestForQuotation::query()->findOrFail($rfq->id), UploadedFile::fake()->create('spec.pdf', 10, 'application/pdf'));
    app(RfqAttachmentStorageService::class)->storeRfqAttachment(RequestForQuotation::query()->findOrFail($rfq->id), UploadedFile::fake()->create('internal.pdf', 10, 'application/pdf'), false);

    $docs = s50Portal($token)->getJson("/api/v1/supplier-self-service/rfqs/{$rfq->id}/attachments")->assertOk()->assertJsonCount(1, 'data')->json('data');
    s50Portal($token)->get("/api/v1/supplier-self-service/rfqs/{$rfq->id}/attachments/{$docs[0]['id']}/download")->assertOk();
    s50Portal(s50Token($this->otherSupplierId))->getJson("/api/v1/supplier-self-service/rfqs/{$rfq->id}/attachments")->assertNotFound();

    $payload = fn (string $action, string $price): array => [
        'action' => $action,
        'valid_until' => now()->addDays(30)->toDateString(),
        'payment_terms_days' => 60,
        'lines' => json_encode([['rfq_line_id' => $line, 'unit_price' => $price, 'lead_time_days' => 14, 'minimum_order_quantity' => '50']]),
        'quote_attachment' => UploadedFile::fake()->create('offer.pdf', 30, 'application/pdf'),
    ];

    s50Portal($token)->post("/api/v1/supplier-self-service/rfqs/{$rfq->id}/bid", $payload('draft', '1.20'), $accept)->assertOk();
    s50Portal($token)->post("/api/v1/supplier-self-service/rfqs/{$rfq->id}/bid", $payload('submit', '1.20'), $accept)->assertOk();
    s50Portal($token)->post("/api/v1/supplier-self-service/rfqs/{$rfq->id}/bid", $payload('submit', '1.10'), $accept)->assertOk();
    s50Portal($token)->post("/api/v1/supplier-self-service/rfqs/{$rfq->id}/bid", $payload('draft', '1.00'), $accept)->assertUnprocessable();

    $row = DB::table('procurement_supplier_quote_lines')->where('rfq_line_id', $line)->first();
    expect((float) $row->unit_price)->toBe(1.1)->and((float) $row->minimum_order_quantity)->toBe(50.0);

    s50Portal(s50Token($this->otherSupplierId))->post("/api/v1/supplier-self-service/rfqs/{$rfq->id}/bid", $payload('submit', '0.50'), $accept)->assertNotFound();
    expect(s50Actions($this->supplierId))->toContain('quote_submitted')->toContain('quote_draft_saved')->toContain('rfq_attachment_downloaded');
});

test('the session ends on logout and the supplier sees only its own activity', function (): void {
    $token = s50Token($this->supplierId);
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertOk();
    s50Buyer($this->buyer);
    $this->postJson('/api/v1/supplier-portal/magic-links', ['supplier_id' => $this->supplierId, 'purpose' => 'login', 'email' => 'a@example.it'])->assertCreated();

    s50Portal($token)->postJson('/api/v1/supplier-self-service/profile-changes', ['phone' => '+39 02 555555'])->assertCreated();
    $activity = s50Portal($token)->getJson('/api/v1/supplier-self-service/activity')->assertOk()->json('data');
    expect(collect($activity)->pluck('actor_type')->unique()->all())->toBe(['supplier']);

    s50Portal($token)->postJson('/api/v1/supplier-self-service/logout')->assertOk()->assertJsonPath('logged_out', true);
    s50Portal($token)->getJson('/api/v1/supplier-self-service/dashboard')->assertUnauthorized();
    expect(s50Actions($this->supplierId))->toContain('logout');
});
