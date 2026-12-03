<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Storage;
use Modules\CollectionRemittances\Models\BankCreditLine;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;

require_once __DIR__.'/CollectionSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    crfSetUp($this);
});

test('settling matured items books the collection on the bank, releases the castelletto and closes the batch', function (): void {
    $this->postJson(CRF_API.'/credit-lines', crfCreditLinePayload($this))->assertCreated();
    [$installment] = crfInvoice($this, 'FT-100', [[now()->addDays(10)->toDateString(), '500.00']]);
    $batchId = $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$installment], ['accounting_mode' => 'SUBJECT_TO_COLLECTION']))->assertCreated()->json('data.id');

    $this->postJson(CRF_API.'/remittances/settle-matured', ['as_of' => now()->addDays(5)->toDateString()])->assertOk()->assertJsonPath('data.settled_items', 0);

    $this->postJson(CRF_API.'/remittances/settle-matured', ['as_of' => now()->addDays(11)->toDateString()])->assertOk()->assertJsonPath('data.settled_items', 1);

    expect(CollectionRemittanceBatch::query()->findOrFail($batchId)->status->value)->toBe('SETTLED')
        ->and((string) BankCreditLine::query()->firstOrFail()->utilized_amount)->toBe('0.00');

    // Idempotent: nothing left to settle.
    $this->postJson(CRF_API.'/remittances/settle-matured', ['as_of' => now()->addDays(30)->toDateString()])->assertOk()->assertJsonPath('data.settled_items', 0);
});

test('the scheduled command settles the matured items of every company', function (): void {
    [$installment] = crfInvoice($this, 'FT-101', [[now()->subDay()->toDateString(), '100.00']]);
    $batchId = $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$installment]))->assertCreated()->json('data.id');

    $this->artisan('collections:settle-matured')->assertSuccessful();

    expect(CollectionRemittanceBatch::query()->findOrFail($batchId)->status->value)->toBe('SETTLED');
});
