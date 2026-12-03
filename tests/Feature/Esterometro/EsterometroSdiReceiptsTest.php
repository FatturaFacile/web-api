<?php

declare(strict_types=1);

use App\Actions\Sdi\ProcessSdiNotification;
use App\Contracts\SdiProvider;
use App\Exceptions\SdiProviderException;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\LazilyRefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Esterometro\Models\SelfInvoice;
use Modules\Esterometro\Models\SelfInvoiceSdiLog;
use Modules\SDI\Enums\FpaStatus;
use Modules\SDI\Models\FpaDocument;

uses(LazilyRefreshDatabase::class);

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An Italian company with a complete seat and an accountant of it, plus a fake SDI channel.
 *
 * @return array{0: Tenant, 1: object}
 */
function esterometroReceiptsSetup(bool $failing = false): array
{
    $tenant = Tenant::factory()->create(['vat_number' => 'IT00743110157', 'fiscal_code' => '00743110157']);
    $tenant->update(['settings' => array_merge((array) ($tenant->settings ?? []), [
        'street' => 'Via Torino 10', 'postal_code' => '20123', 'city' => 'Milano', 'province' => 'MI',
    ])]);

    $user = User::factory()->create();
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => 'accountant', 'permissions' => json_encode([])]);
    Sanctum::actingAs($user);
    test()->withHeader('X-Tenant-Id', (string) $tenant->id);

    $provider = new class($failing) implements SdiProvider
    {
        public int $sent = 0;

        public function __construct(public bool $failing) {}

        public function name(): string
        {
            return 'esterometro-fake';
        }

        public function send(string $fileName, string $xml): array
        {
            if ($this->failing) {
                throw new SdiProviderException('Gateway timeout');
            }

            $this->sent++;

            return ['uuid' => 'ester-uuid-'.$this->sent, 'response' => []];
        }
    };
    app()->instance(SdiProvider::class, $provider);

    return [$tenant, $provider];
}

function esterometroCreateTd17(): string
{
    $response = test()->postJson('/api/v1/esterometro/self-invoices', [
        'document_type' => 'TD17',
        'integration_date' => '2026-04-12',
        'supplier_country_code' => 'CH',
        'supplier_name' => 'Swiss Cloud AG',
        'supplier_vat_number' => 'CHE123456789MWST',
        'supplier_address' => ['street' => 'Bahnhofstrasse 1', 'postal_code' => '8001', 'city' => 'Zurich'],
        'original_invoice_number' => 'CH-2026-88',
        'original_invoice_date' => '2026-04-10',
        'original_currency' => 'CHF',
        'exchange_rate' => 1.05,
        'validate_and_reconcile' => true,
        'lines' => [['description' => 'SaaS Infrastructure', 'quantity' => 1, 'unit_price_original' => 1000, 'vat_rate' => 22, 'deductibility_percent' => 100]],
    ])->assertCreated();

    return (string) $response->json('data.id');
}

function esterometroReceipt(string $uuid, string $event, ?string $message = null): void
{
    app(ProcessSdiNotification::class)->execute(['provider' => 'esterometro-fake', 'uuid' => $uuid, 'event_type' => $event, 'message' => $message]);
}

it('opens an envelope when a self-invoice is sent and links it to the self-invoice', function (): void {
    esterometroReceiptsSetup();
    $id = esterometroCreateTd17();

    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/send-sdi")
        ->assertOk()
        ->assertJsonPath('data.status', 'SENT_TO_SDI');

    $selfInvoice = SelfInvoice::query()->findOrFail($id);
    $envelope = FpaDocument::withoutGlobalScopes()->findOrFail($selfInvoice->linked_fpa_document_id);

    expect($envelope->status)->toBe(FpaStatus::Transmitted)
        ->and($envelope->sdi_identifier)->toBe('ester-uuid-1')
        ->and($envelope->document_type)->toBe('TD17')
        ->and($envelope->invoice_id)->toBeNull()
        ->and($envelope->file_name)->toBe($selfInvoice->sdi_filename)
        ->and($envelope->sha256_hash)->toHaveLength(64);
});

it('marks the self-invoice delivered when the poll or the webhook delivers an RC, once', function (): void {
    esterometroReceiptsSetup();
    $id = esterometroCreateTd17();
    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/send-sdi")->assertOk();

    esterometroReceipt('ester-uuid-1', 'RC');
    esterometroReceipt('ester-uuid-1', 'RC');

    $selfInvoice = SelfInvoice::query()->findOrFail($id);
    $envelope = FpaDocument::withoutGlobalScopes()->findOrFail($selfInvoice->linked_fpa_document_id);

    expect($selfInvoice->status->value)->toBe('DELIVERED_RC')
        ->and($selfInvoice->sdi_status->value)->toBe('DELIVERED_RC')
        ->and($selfInvoice->delivered_at)->not->toBeNull()
        ->and($envelope->status)->toBe(FpaStatus::Delivered)
        ->and(SelfInvoiceSdiLog::query()->where('self_invoice_id', $id)->where('event_type', 'RECEIPT_RC')->count())->toBe(1);
});

it('rejects the self-invoice on an NS and allows the correction to be sent again with a new envelope', function (): void {
    esterometroReceiptsSetup();
    $id = esterometroCreateTd17();
    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/send-sdi")->assertOk();

    esterometroReceipt('ester-uuid-1', 'NS', '00404 duplicated file');

    $rejected = SelfInvoice::query()->findOrFail($id);
    $first = (string) $rejected->linked_fpa_document_id;

    expect($rejected->status->value)->toBe('REJECTED_NS')
        ->and($rejected->rejection_code)->not->toBeNull()
        ->and(FpaDocument::withoutGlobalScopes()->findOrFail($first)->status)->toBe(FpaStatus::Rejected);

    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/send-sdi")->assertOk();

    $resent = SelfInvoice::query()->findOrFail($id);
    $second = FpaDocument::withoutGlobalScopes()->findOrFail($resent->linked_fpa_document_id);

    expect($resent->linked_fpa_document_id)->not->toBe($first)
        ->and($second->parent_fpa_document_id)->toBe($first)
        ->and($resent->status->value)->toBe('SENT_TO_SDI');

    // A late receipt of the first transmission cannot move the new one.
    esterometroReceipt('ester-uuid-1', 'RC');
    expect(SelfInvoice::query()->findOrFail($id)->status->value)->toBe('SENT_TO_SDI');

    esterometroReceipt('ester-uuid-2', 'RC');
    expect(SelfInvoice::query()->findOrFail($id)->status->value)->toBe('DELIVERED_RC');
});

it('keeps MC, AT, MT, SE and outcome receipts in the history without moving a valid file', function (): void {
    esterometroReceiptsSetup();
    $id = esterometroCreateTd17();
    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/send-sdi")->assertOk();

    foreach (['MC', 'AT', 'MT', 'SE', 'NEC1'] as $event) {
        esterometroReceipt('ester-uuid-1', $event, "{$event} note");
    }

    $selfInvoice = SelfInvoice::query()->findOrFail($id);
    $events = SelfInvoiceSdiLog::query()->where('self_invoice_id', $id)->pluck('event_type')->all();

    expect($selfInvoice->status->value)->toBe('SENT_TO_SDI')
        ->and($events)->toContain('RECEIPT_MC', 'RECEIPT_AT', 'RECEIPT_MT', 'RECEIPT_SE', 'OUTCOME_ACCEPTED');

    esterometroReceipt('ester-uuid-1', 'DT');
    expect(SelfInvoice::query()->findOrFail($id)->status->value)->toBe('DELIVERED_RC');
});

it('ignores a receipt for an unknown transmission', function (): void {
    esterometroReceiptsSetup();
    $id = esterometroCreateTd17();
    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/send-sdi")->assertOk();

    esterometroReceipt('somebody-else', 'RC');

    expect(SelfInvoice::query()->findOrFail($id)->status->value)->toBe('SENT_TO_SDI');
});

it('still accepts the manual notification endpoint, now with every receipt code', function (): void {
    esterometroReceiptsSetup();
    $id = esterometroCreateTd17();
    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/send-sdi")->assertOk();

    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/sdi-notification", ['notification_type' => 'MC'])
        ->assertOk()
        ->assertJsonPath('data.status', 'SENT_TO_SDI');

    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/sdi-notification", ['notification_type' => 'RC'])
        ->assertOk()
        ->assertJsonPath('data.status', 'DELIVERED_RC');

    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/sdi-notification", ['notification_type' => 'XX'])
        ->assertUnprocessable();
});

it('records the failed transmission on the envelope', function (): void {
    esterometroReceiptsSetup(failing: true);
    $id = esterometroCreateTd17();

    $this->postJson("/api/v1/esterometro/self-invoices/{$id}/send-sdi")->assertStatus(502);

    $selfInvoice = SelfInvoice::query()->findOrFail($id);
    $envelope = FpaDocument::withoutGlobalScopes()->findOrFail($selfInvoice->linked_fpa_document_id);

    expect($selfInvoice->status->value)->toBe('FAILED_TRANSMISSION')
        ->and($envelope->status)->toBe(FpaStatus::ValidationFailed)
        ->and($envelope->sdi_identifier)->toBeNull();
});

it('writes the VAT registers by document type: TD21 sales only and not deductible, TD20 purchases only', function (): void {
    esterometroReceiptsSetup();

    $td21 = $this->postJson('/api/v1/esterometro/self-invoices', [
        'document_type' => 'TD21',
        'integration_date' => '2026-04-12',
        'original_invoice_number' => 'EXP-77',
        'original_invoice_date' => '2026-04-10',
        'lines' => [['description' => 'Splafonamento', 'quantity' => 1, 'unit_price_original' => 1000, 'vat_rate' => 22]],
    ])->assertCreated()
        ->assertJsonPath('data.document_type', 'TD21')
        ->assertJsonPath('data.vat_amount_eur', 220)
        ->assertJsonPath('data.deductible_vat_eur', 0);

    $this->postJson('/api/v1/esterometro/self-invoices/'.$td21->json('data.id').'/reconcile-vat')->assertOk();
    $reconciled21 = SelfInvoice::query()->findOrFail($td21->json('data.id'));

    expect($reconciled21->sales_vat_entry_id)->not->toBeNull()
        ->and($reconciled21->purchase_vat_entry_id)->toBeNull()
        ->and($reconciled21->is_vat_reconciled)->toBeTrue();

    $td20 = $this->postJson('/api/v1/esterometro/self-invoices', [
        'document_type' => 'TD20',
        'integration_date' => '2026-04-12',
        'regularization_trigger' => 'omitted_4_months',
        'supplier_country_code' => 'IT',
        'supplier_name' => 'Fornitore Srl',
        'supplier_vat_number' => 'IT01234567897',
        'lines' => [['description' => 'Fornitura', 'quantity' => 1, 'unit_price_original' => 500, 'vat_rate' => 22, 'deductibility_percent' => 100]],
    ])->assertCreated();

    $this->postJson('/api/v1/esterometro/self-invoices/'.$td20->json('data.id').'/reconcile-vat')->assertOk();
    $reconciled20 = SelfInvoice::query()->findOrFail($td20->json('data.id'));

    expect($reconciled20->sales_vat_entry_id)->toBeNull()
        ->and($reconciled20->purchase_vat_entry_id)->not->toBeNull();
});

it('refuses to build the XML of a self-invoice with incomplete supplier data instead of inventing it', function (): void {
    esterometroReceiptsSetup();

    $this->postJson('/api/v1/esterometro/self-invoices', [
        'document_type' => 'TD17',
        'integration_date' => '2026-04-12',
        'supplier_country_code' => 'CH',
        'supplier_name' => 'Swiss Cloud AG',
        'supplier_vat_number' => 'CHE123456789MWST',
        'original_currency' => 'EUR',
        'validate_and_reconcile' => true,
        'lines' => [['description' => 'SaaS', 'quantity' => 1, 'unit_price_original' => 100, 'vat_rate' => 22]],
    ])->assertUnprocessable();
});
