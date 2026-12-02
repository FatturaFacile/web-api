<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\DangerousGoods\Application\Services\ReachOpchimSdsDispatchService;
use Modules\DangerousGoods\Domain\Enums\DeliveryStatus;
use Modules\DangerousGoods\Domain\Enums\SdsStatus;
use Modules\DangerousGoods\Domain\Enums\SdsTrigger;
use Modules\DangerousGoods\Mail\SdsDeliveryMail;
use Modules\DangerousGoods\Models\CustomerSdsDelivery;
use Modules\DangerousGoods\Models\SdsDocumentRevision;
use Modules\Invoicing\Events\DeliveryNoteDispatching;
use Modules\Invoicing\Events\DeliveryNoteIssuedEvent;
use Modules\Invoicing\Events\InvoicePostedEvent;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Invoicing\Models\SalesInvoiceItem;

require_once __DIR__.'/DangerousGoodsSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => dgSetUp($this));

test('the first delivery note sends the active sheet in the language of the customer and writes the ledger', function (): void {
    $product = dgProduct($this, '1263-II', [], 'Vernice Alfa');
    $german = dgActiveSds($this, $product, 'de');
    dgActiveSds($this, $product, 'it');
    $customer = dgCustomer(['document_language' => 'de', 'email' => 'einkauf@kunde.example']);
    $note = dgNote($customer, [[$product, 2]]);

    dgDispatch($this, $note);

    $delivery = CustomerSdsDelivery::query()->sole();

    expect($delivery->customer_id)->toBe($customer->id)
        ->and($delivery->product_id)->toBe($product->id)
        ->and($delivery->sds_document_revision_id)->toBe($german->id)
        ->and($delivery->trigger_type)->toBe(SdsTrigger::FirstSupplyDdt)
        ->and($delivery->source_document_type)->toBe('ddt')
        ->and($delivery->source_document_id)->toBe($note->id)
        ->and($delivery->language_sent)->toBe('de')
        ->and($delivery->dispatch_channel->value)->toBe('email')
        ->and($delivery->recipient_email)->toBe('einkauf@kunde.example')
        ->and($delivery->sds_sha256_snapshot)->toBe($german->file_hash_sha256)
        ->and($delivery->delivery_status)->toBe(DeliveryStatus::Sent)
        ->and($delivery->sent_at)->not->toBeNull();

    Mail::assertSent(SdsDeliveryMail::class, fn (SdsDeliveryMail $mail): bool => $mail->hasTo('einkauf@kunde.example') && str_contains($mail->subjectLine, 'Vernice Alfa') && str_starts_with($mail->subjectLine, 'Sicherheitsdatenblatt'));
    Mail::assertSentCount(1);
});

test('a repeat purchase of the same revision is not sent again', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'it');
    $customer = dgCustomer();

    dgDispatch($this, dgNote($customer, [[$product, 1]]));
    dgDispatch($this, dgNote($customer, [[$product, 4]]));

    expect(CustomerSdsDelivery::query()->count())->toBe(1);
    Mail::assertSentCount(1);
});

test('a customer that never got the new revision gets it with the next purchase', function (): void {
    $product = dgProduct($this, '1263-II');
    $first = dgActiveSds($this, $product, 'it');
    $customer = dgCustomer();

    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    $second = dgActiveSds($this, $product, 'it');

    expect($first->refresh()->status)->toBe(SdsStatus::Superseded)->and($second->version_number)->toBe('2.0');

    // The customer bought within 12 months: publishing sent 2.0 already, a new purchase adds nothing.
    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    expect(CustomerSdsDelivery::query()->where('customer_id', $customer->id)->pluck('sds_document_revision_id')->all())->toEqualCanonicalizing([$first->id, $second->id]);
});

test('an Italian company with a PEC address receives the sheet on the PEC', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'it');
    $customer = dgCustomer(['country' => 'IT', 'email' => 'info@azienda.example', 'pec' => 'azienda@pec.example']);

    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    $delivery = CustomerSdsDelivery::query()->sole();

    expect($delivery->dispatch_channel->value)->toBe('pec')
        ->and($delivery->recipient_pec)->toBe('azienda@pec.example')
        ->and($delivery->recipient_email)->toBe('info@azienda.example');

    Mail::assertSent(SdsDeliveryMail::class, fn (SdsDeliveryMail $mail): bool => $mail->hasTo('azienda@pec.example') && ! $mail->hasTo('info@azienda.example'));
});

test('a customer abroad with a PEC address still gets the sheet by e-mail', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'en');
    $customer = dgCustomer(['country' => 'DE', 'document_language' => null, 'email' => 'buy@kunde.example', 'pec' => 'x@pec.example']);

    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    expect(CustomerSdsDelivery::query()->sole()->dispatch_channel->value)->toBe('email');
    Mail::assertSent(SdsDeliveryMail::class, fn (SdsDeliveryMail $mail): bool => $mail->hasTo('buy@kunde.example'));
});

test('the sheet falls back to English when the language of the customer has none', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'it');
    dgActiveSds($this, $product, 'en');
    $customer = dgCustomer(['country' => 'FR', 'document_language' => 'fr']);

    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    expect(CustomerSdsDelivery::query()->sole()->language_sent)->toBe('en');
});

test('the language of the country is used when the customer has no preferred language', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'de');
    dgActiveSds($this, $product, 'en');
    $customer = dgCustomer(['country' => 'CH', 'document_language' => null]);

    expect(app(ReachOpchimSdsDispatchService::class)->customerLanguage($customer))->toBe('de');

    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    expect(CustomerSdsDelivery::query()->sole()->language_sent)->toBe('de');
});

test('nothing is sent for a product without dangerous goods profile or without an active sheet', function (): void {
    $plain = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Carta', 'unit_measure' => 'PZ']);
    $unsheeted = dgProduct($this, '1263-II');
    $customer = dgCustomer();

    dgDispatch($this, dgNote($customer, [[$plain, 1], [$unsheeted, 1]]));

    expect(CustomerSdsDelivery::query()->count())->toBe(0);
    Mail::assertNothingSent();
});

test('a customer without any address is recorded as a failed dispatch and gets the sheet when it has one', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'it');
    $customer = dgCustomer(['email' => null, 'pec' => null]);

    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    $failed = CustomerSdsDelivery::query()->sole();

    expect($failed->delivery_status)->toBe(DeliveryStatus::Failed)->and($failed->error_message)->toBe('NO_RECIPIENT');
    Mail::assertNothingSent();

    $customer->update(['email' => 'nuovo@cliente.example']);
    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    expect(CustomerSdsDelivery::query()->count())->toBe(2)->and(CustomerSdsDelivery::query()->where('delivery_status', 'sent')->count())->toBe(1);
});

test('a sheet whose stored file no longer matches its fingerprint is not sent and is retried later', function (): void {
    $product = dgProduct($this, '1263-II');
    $revision = dgActiveSds($this, $product, 'it');
    $disk = Storage::disk($revision->disk);
    $original = (string) $disk->get($revision->file_path);
    $customer = dgCustomer();

    $disk->put($revision->file_path, 'tampered');
    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    $failed = CustomerSdsDelivery::query()->sole();

    expect($failed->delivery_status)->toBe(DeliveryStatus::Failed)->and($failed->error_message)->toBe('SDS_INTEGRITY_MISMATCH');
    Mail::assertNothingSent();

    $disk->put($revision->file_path, $original);
    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    expect(CustomerSdsDelivery::query()->where('delivery_status', 'sent')->count())->toBe(1);
    Mail::assertSentCount(1);
});

test('the first supply on an invoice sends the sheet, with the invoice as source', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'it');
    $customer = dgCustomer();

    $invoice = SalesInvoice::create(['tenant_id' => $this->tenant->id, 'contact_id' => $customer->id, 'invoice_number' => 'INV-'.Str::random(5), 'date' => now()->toDateString(), 'status' => 'posted']);
    SalesInvoiceItem::create(['tenant_id' => $this->tenant->id, 'invoice_id' => $invoice->id, 'product_id' => $product->id, 'description' => 'Vernice', 'quantity' => 3]);

    $results = app(ReachOpchimSdsDispatchService::class)->dispatchForInvoice((string) $invoice->id);

    $delivery = CustomerSdsDelivery::query()->sole();

    expect($results)->toHaveCount(1)
        ->and($results[0]['status'])->toBe('queued')
        ->and($delivery->trigger_type)->toBe(SdsTrigger::FirstSupplyInvoice)
        ->and($delivery->source_document_type)->toBe('invoice')
        ->and($delivery->source_document_id)->toBe($invoice->id)
        ->and($delivery->delivery_status)->toBe(DeliveryStatus::Sent);

    // The same invoice twice, or a delivery note of the same revision afterwards, sends nothing more.
    expect(app(ReachOpchimSdsDispatchService::class)->dispatchForInvoice((string) $invoice->id)[0]['status'])->toBe('already_delivered');
    Mail::assertSentCount(1);
});

test('the dangerous goods listeners are registered on the delivery note and invoice events', function (): void {
    expect(Event::hasListeners(InvoicePostedEvent::class))->toBeTrue()
        ->and(Event::hasListeners(DeliveryNoteIssuedEvent::class))->toBeTrue()
        ->and(Event::hasListeners(DeliveryNoteDispatching::class))->toBeTrue();
});

test('publishing a revision sends it to the customers that bought within twelve months and to nobody else', function (): void {
    $product = dgProduct($this, '1263-II', [], 'Vernice Alfa');
    $first = dgActiveSds($this, $product, 'it');

    $recent = dgCustomer(['email' => 'recent@cliente.example']);
    $stale = dgCustomer(['email' => 'stale@cliente.example']);
    $cancelled = dgCustomer(['email' => 'cancelled@cliente.example']);
    $private = dgCustomer(['email' => 'private@cliente.example', 'company_name' => null, 'vat_number' => null, 'first_name' => 'Mario', 'last_name' => 'Rossi']);
    $erased = dgCustomer(['email' => 'erased@cliente.example', 'anonymized_at' => now()]);
    $otherProduct = dgProduct($this, '1830-II');
    $elsewhere = dgCustomer(['email' => 'other@cliente.example']);

    dgNote($recent, [[$product, 1]], now()->subMonths(2)->toDateString(), 'issued');
    dgNote($stale, [[$product, 1]], now()->subMonths(13)->toDateString(), 'issued');
    dgNote($cancelled, [[$product, 1]], now()->subMonths(1)->toDateString(), 'cancelled');
    dgNote($private, [[$product, 1]], now()->subMonths(1)->toDateString(), 'issued');
    dgNote($erased, [[$product, 1]], now()->subMonths(1)->toDateString(), 'issued');
    dgNote($elsewhere, [[$otherProduct, 1]], now()->subMonths(1)->toDateString(), 'issued');

    $second = dgUploadSds($this, $product, 'it', ['change_summary' => 'New H statements']);

    $this->getJson(DG_API.'/sds-revisions/'.$second->id.'/audience')->assertOk()
        ->assertJsonPath('data.eligible_customers', 1)
        ->assertJsonPath('data.will_receive', 1)
        ->assertJsonPath('data.customer_ids', [$recent->id]);

    dgPublishSds($this, $second);

    $deliveries = CustomerSdsDelivery::query()->get();

    expect($deliveries)->toHaveCount(1)
        ->and($deliveries[0]->customer_id)->toBe($recent->id)
        ->and($deliveries[0]->sds_document_revision_id)->toBe($second->id)
        ->and($deliveries[0]->trigger_type)->toBe(SdsTrigger::RevisionUpdate12m)
        ->and($deliveries[0]->delivery_status)->toBe(DeliveryStatus::Sent)
        ->and($first->refresh()->status)->toBe(SdsStatus::Superseded)
        ->and($second->refresh()->status)->toBe(SdsStatus::Active)
        ->and($second->published_by_user_id)->toBe($this->actor->id)
        ->and($second->published_at)->not->toBeNull();

    Mail::assertSent(SdsDeliveryMail::class, fn (SdsDeliveryMail $mail): bool => $mail->hasTo('recent@cliente.example') && str_contains($mail->subjectLine, '2.0'));
    Mail::assertSentCount(1);

    // The audience of an already published revision is empty, a second run adds nothing.
    expect(app(ReachOpchimSdsDispatchService::class)->redispatchRevision($second))->toBe(['dispatched' => 0, 'skipped' => 0])
        ->and(CustomerSdsDelivery::query()->count())->toBe(1);
});

test('a revision only reaches the customers whose language resolves to it', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'it');
    $italian = dgCustomer(['document_language' => 'it']);
    $german = dgCustomer(['document_language' => 'de', 'country' => 'DE']);

    dgNote($italian, [[$product, 1]], now()->subMonth()->toDateString(), 'issued');
    dgNote($german, [[$product, 1]], now()->subMonth()->toDateString(), 'issued');

    $deutsch = dgUploadSds($this, $product, 'de');

    $this->getJson(DG_API.'/sds-revisions/'.$deutsch->id.'/audience')->assertOk()->assertJsonPath('data.will_receive', 1);

    dgPublishSds($this, $deutsch);

    $delivery = CustomerSdsDelivery::query()->sole();

    expect($delivery->customer_id)->toBe($german->id)->and($delivery->language_sent)->toBe('de');
});

test('a draft is published once and the previous revision of the same language is superseded', function (): void {
    $product = dgProduct($this, '1263-II');
    $draft = dgUploadSds($this, $product, 'it');

    expect($draft->status)->toBe(SdsStatus::Draft)->and($draft->version_number)->toBe('1.0');

    $this->postJson(DG_API.'/sds-revisions/'.$draft->id.'/publish', [])->assertStatus(422)->assertJsonValidationErrors('confirm');
    dgPublishSds($this, $draft);
    $this->postJson(DG_API.'/sds-revisions/'.$draft->id.'/publish', ['confirm' => true])->assertStatus(422)->assertJsonPath('code', 'SDS_REVISION_NOT_DRAFT');

    $german = dgActiveSds($this, $product, 'de');
    $next = dgActiveSds($this, $product, 'it');

    expect($draft->refresh()->status)->toBe(SdsStatus::Superseded)
        ->and($german->refresh()->status)->toBe(SdsStatus::Active)
        ->and($next->version_number)->toBe('2.0')
        ->and(SdsDocumentRevision::query()->where('product_id', $product->id)->where('status', 'active')->count())->toBe(2);
});

test('the uploaded file is fingerprinted, checked and listed per product', function (): void {
    $product = dgProduct($this, '1263-II');
    $content = '%PDF-1.4 exact content '.Str::random(12);

    $response = $this->post(DG_API.'/products/'.$product->id.'/sds-revisions', [
        'file' => UploadedFile::fake()->createWithContent('scheda.pdf', $content),
        'language' => 'it', 'revision_date' => '2026-10-01', 'effective_date' => '2026-10-15', 'version_number' => '3.1',
        'reach_compliant' => true, 'opchim_compliant' => true, 'is_extended_sds' => true, 'change_summary' => 'H statements changed',
    ], ['Accept' => 'application/json'])->assertCreated()
        ->assertJsonPath('data.file_hash_sha256', hash('sha256', $content))
        ->assertJsonPath('data.version_number', '3.1')
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.is_extended_sds', true)
        ->assertJsonPath('data.file_name', 'scheda.pdf');

    $this->post(DG_API.'/products/'.$product->id.'/sds-revisions', [
        'file' => UploadedFile::fake()->create('x.pdf', 5, 'application/pdf'), 'language' => 'it', 'revision_date' => '2026-10-01', 'version_number' => '3.1',
    ], ['Accept' => 'application/json'])->assertStatus(422)->assertJsonPath('code', 'SDS_VERSION_EXISTS');

    $this->post(DG_API.'/products/'.$product->id.'/sds-revisions', [
        'file' => UploadedFile::fake()->create('x.exe', 5), 'language' => 'it', 'revision_date' => '2026-10-01',
    ], ['Accept' => 'application/json'])->assertStatus(422)->assertJsonValidationErrors('file');

    $this->post(DG_API.'/products/'.$product->id.'/sds-revisions', [
        'file' => UploadedFile::fake()->create('x.pdf', 5, 'application/pdf'), 'language' => 'es', 'revision_date' => '2026-10-01',
    ], ['Accept' => 'application/json'])->assertStatus(422)->assertJsonValidationErrors('language');

    $this->getJson(DG_API.'/products/'.$product->id.'/sds-revisions')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $response->json('data.id'));
    $this->getJson(DG_API.'/products/'.$product->id.'/sds-revisions?language=de')->assertOk()->assertJsonCount(0, 'data');
});

test('a manual resend always goes out, even when the revision was delivered already', function (): void {
    $product = dgProduct($this, '1263-II');
    $revision = dgActiveSds($this, $product, 'it');
    $customer = dgCustomer();

    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    $this->postJson(DG_API.'/sds-deliveries/manual-send', ['customer_id' => $customer->id, 'product_id' => $product->id])->assertCreated()
        ->assertJsonPath('data.trigger_type', 'manual_resend')
        ->assertJsonPath('data.delivery_status', 'sent')
        ->assertJsonPath('data.revision_version', '1.0')
        ->assertJsonPath('data.sds_sha256_snapshot', $revision->file_hash_sha256);

    $this->postJson(DG_API.'/sds-deliveries/manual-send', ['customer_id' => $customer->id, 'product_id' => $product->id, 'language' => 'it'])->assertCreated();

    expect(CustomerSdsDelivery::query()->count())->toBe(3);
    Mail::assertSentCount(3);

    $other = dgProduct($this, '1830-II');
    $this->postJson(DG_API.'/sds-deliveries/manual-send', ['customer_id' => $customer->id, 'product_id' => $other->id])->assertStatus(422)->assertJsonPath('code', 'SDS_NO_ACTIVE_REVISION');
    $this->postJson(DG_API.'/sds-deliveries/manual-send', ['customer_id' => (string) Str::uuid(), 'product_id' => $product->id])->assertStatus(422)->assertJsonValidationErrors('customer_id');
});

test('the evidentiary ledger cannot be rewritten or deleted, only its delivery tracking moves', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'it');
    $customer = dgCustomer();
    dgDispatch($this, dgNote($customer, [[$product, 1]]));

    $delivery = CustomerSdsDelivery::query()->sole();
    $hash = $delivery->sds_sha256_snapshot;

    foreach (['sds_sha256_snapshot' => str_repeat('0', 64), 'language_sent' => 'fr', 'recipient_email' => 'other@example.com', 'trigger_type' => 'manual_resend', 'customer_id' => (string) Str::uuid()] as $field => $value) {
        expect(fn () => $delivery->update([$field => $value]))->toThrow(LogicException::class);
        $delivery->refresh();
    }

    expect(fn () => $delivery->delete())->toThrow(LogicException::class)
        ->and(fn () => $delivery->forceDelete())->toThrow(LogicException::class)
        ->and(CustomerSdsDelivery::query()->count())->toBe(1);

    $delivery->update(['delivery_status' => DeliveryStatus::Delivered, 'delivered_at' => now(), 'provider_message_id' => '<abc@mail.example>']);

    expect($delivery->refresh()->delivery_status)->toBe(DeliveryStatus::Delivered)
        ->and($delivery->provider_message_id)->toBe('<abc@mail.example>')
        ->and($delivery->sds_sha256_snapshot)->toBe($hash);
});

test('the ledger is filtered, exported and kept inside the company', function (): void {
    $product = dgProduct($this, '1263-II', [], 'Vernice Alfa');
    $revision = dgActiveSds($this, $product, 'it');
    $alpha = dgCustomer(['company_name' => 'Alfa Srl']);
    $beta = dgCustomer(['company_name' => 'Beta Srl', 'email' => null, 'pec' => null]);

    dgDispatch($this, dgNote($alpha, [[$product, 1]]));
    dgDispatch($this, dgNote($beta, [[$product, 1]]));
    $this->postJson(DG_API.'/sds-deliveries/manual-send', ['customer_id' => $alpha->id, 'product_id' => $product->id])->assertCreated();

    $this->getJson(DG_API.'/sds-deliveries')->assertOk()->assertJsonCount(3, 'data')->assertJsonPath('meta.total', 3);
    $this->getJson(DG_API.'/sds-deliveries?customer_id='.$alpha->id)->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(DG_API.'/sds-deliveries?status=failed')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.customer_id', $beta->id);
    $this->getJson(DG_API.'/sds-deliveries?trigger=manual_resend')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(DG_API.'/sds-deliveries?product_id='.$product->id.'&from='.now()->toDateString().'&to='.now()->toDateString())->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(DG_API.'/sds-deliveries?from='.now()->addDay()->toDateString())->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(DG_API.'/sds-deliveries?status=unknown')->assertStatus(422);

    $csv = $this->get(DG_API.'/sds-deliveries/export?format=csv&status=sent');
    $csv->assertOk();

    expect((string) $csv->headers->get('Content-Disposition'))->toContain('sds-ledger-')
        ->and($csv->getContent())->toContain('Alfa Srl')->toContain($revision->file_hash_sha256)->toContain('Vernice Alfa')->toContain('first_supply_ddt')
        ->and($csv->getContent())->not->toContain('Beta Srl');

    $pdf = $this->get(DG_API.'/sds-deliveries/export?format=pdf');
    $pdf->assertOk();

    expect((string) $pdf->headers->get('Content-Type'))->toContain('application/pdf')->and(substr((string) $pdf->getContent(), 0, 4))->toBe('%PDF');

    logisticsUser($this->otherTenant);

    $this->getJson(DG_API.'/sds-deliveries')->assertOk()->assertJsonCount(0, 'data');
});

test('a customer of another company is never reached by the audience of a product', function (): void {
    $product = dgProduct($this, '1263-II');
    dgActiveSds($this, $product, 'it');

    $foreign = app(TenantContext::class)->runWithTenant($this->otherTenant, fn (): Contact => dgCustomer(['email' => 'foreign@cliente.example']));

    $second = dgUploadSds($this, $product, 'it');
    $this->getJson(DG_API.'/sds-revisions/'.$second->id.'/audience')->assertOk()->assertJsonPath('data.will_receive', 0);

    $this->postJson(DG_API.'/sds-deliveries/manual-send', ['customer_id' => $foreign->id, 'product_id' => $product->id])->assertStatus(422)->assertJsonValidationErrors('customer_id');
});
