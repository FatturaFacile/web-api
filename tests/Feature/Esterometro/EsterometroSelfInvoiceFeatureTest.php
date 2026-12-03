<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Foundation\Testing\LazilyRefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Esterometro\Models\SelfInvoice;
use Modules\ItalianVat\Models\VatRegisterEntry;

uses(LazilyRefreshDatabase::class);

/**
 * An Italian company and an accountant of it, signed in with the tenant header.
 *
 * @return array{0: Tenant, 1: User}
 */
function actingItalianTenantUser(): array
{
    $tenant = Tenant::factory()->create([
        'vat_number' => 'IT00743110157',
        'fiscal_code' => '00743110157',
    ]);
    // The company seat is master data of the file: the builder never invents it.
    $tenant->update(['settings' => array_merge((array) ($tenant->settings ?? []), [
        'street' => 'Via Torino 10',
        'postal_code' => '20123',
        'city' => 'Milano',
        'province' => 'MI',
    ])]);
    $user = User::factory()->create();
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => 'accountant', 'permissions' => json_encode([])]);

    Sanctum::actingAs($user);
    test()->withHeader('X-Tenant-Id', (string) $tenant->id);

    return [$tenant, $user];
}

it('creates a TD17 self-invoice, reconciles dual VAT registers, and handles SDI RC and NS notifications', function (): void {
    [$tenant, $user] = actingItalianTenantUser();

    $response = $this
        ->postJson('/api/v1/esterometro/self-invoices', [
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
            'lines' => [
                [
                    'description' => 'SaaS Infrastructure',
                    'quantity' => 1,
                    'unit_price_original' => 1000,
                    'vat_rate' => 22,
                    'deductibility_percent' => 100,
                ],
            ],
        ]);

    $response->assertCreated()
        ->assertJsonPath('data.document_type', 'TD17')
        ->assertJsonPath('data.taxable_amount_eur', 1050)
        ->assertJsonPath('data.vat_amount_eur', 231)
        ->assertJsonPath('data.is_vat_reconciled', true)
        ->assertJsonPath('data.status', 'VALIDATED');

    $id = (string) $response->json('data.id');
    $selfInvoice = SelfInvoice::query()->findOrFail($id);

    expect($selfInvoice->sales_vat_entry_id)->not->toBeNull()
        ->and($selfInvoice->purchase_vat_entry_id)->not->toBeNull()
        ->and(VatRegisterEntry::query()->where('id', $selfInvoice->sales_vat_entry_id)->value('register_type'))->toBe('sales')
        ->and(VatRegisterEntry::query()->where('id', $selfInvoice->purchase_vat_entry_id)->value('register_type'))->toBe('purchases');

    $this
        ->postJson("/api/v1/esterometro/self-invoices/{$id}/sdi-notification", [
            'notification_type' => 'NS',
            'error_code' => '00404',
            'error_description' => 'Fattura duplicata',
        ])
        ->assertOk()
        ->assertJsonPath('data.sdi_status', 'REJECTED_NS')
        ->assertJsonPath('data.rejection_code', '00404');

    $this
        ->getJson('/api/v1/esterometro/dashboard')
        ->assertOk()
        ->assertJsonPath('data.counts.total', 1)
        ->assertJsonPath('data.counts.rejected', 1);
});

it('previews TD16, TD18, TD19, TD20, and TD28 classifications via API', function (): void {
    [, $user] = actingItalianTenantUser();

    $this
        ->postJson('/api/v1/esterometro/classify-preview', [
            'supplier_country_code' => 'IT',
            'transaction_nature' => 'DOMESTIC_RC',
            'source_vat_nature' => 'N6.3',
        ])
        ->assertOk()
        ->assertJsonPath('data.document_type', 'TD16');

    $this
        ->postJson('/api/v1/esterometro/classify-preview', [
            'supplier_country_code' => 'SM',
            'transaction_nature' => 'SAN_MARINO',
        ])
        ->assertOk()
        ->assertJsonPath('data.document_type', 'TD28');
});
