<?php

declare(strict_types=1);

use App\Models\Tenant;
use Carbon\CarbonImmutable;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\Inventory\Contracts\DoubleEntryMovementServiceInterface;
use Modules\Inventory\DTOs\StockTransferDTO;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\InventoryPeriodClosing;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Services\InventoryPeriodClosingService;
use Modules\Inventory\Services\InventoryRevaluationService;
use Tests\Support\InventoryValuationFixtures as Fx;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    ['tenant' => $this->tenant, 'user' => $this->user] = Fx::actingTenantUser();
    $this->tenantId = (string) $this->tenant->id;
    ['warehouse' => $this->warehouse, 'bin' => $this->bin] = Fx::warehouseWithBin($this->tenantId);

    // The month that just ended, with an open fiscal period covering it.
    $this->period = InventoryPeriodClosingService::previousPeriod();
    [$this->periodStart, $this->periodEnd] = InventoryPeriodClosingService::bounds($this->period);
    Fx::fiscalYear($this->tenantId, (int) $this->periodEnd->format('Y'));
    // In January the day after the period end belongs to the next year.
    if ($this->periodEnd->addDay()->format('Y') !== $this->periodEnd->format('Y')) {
        Fx::fiscalYear($this->tenantId, (int) $this->periodEnd->addDay()->format('Y'));
    }
    $this->item = Fx::item($this->tenantId, 'weighted_average');
    Fx::receive($this->item, $this->bin, 10, 5.00);
});

/**
 * @return array<string, array{debit: float, credit: float}>
 */
function closingJournalLines(string $journalEntryId): array
{
    $journal = JournalEntry::query()->with('lines')->findOrFail($journalEntryId);
    $codes = ChartOfAccount::query()->whereIn('id', $journal->lines->pluck('account_id'))->pluck('account_code', 'id');
    $result = [];

    foreach ($journal->lines as $line) {
        $code = (string) $codes[$line->account_id];
        $result[$code] = ['debit' => round(($result[$code]['debit'] ?? 0.0) + (float) $line->debit_amount, 2), 'credit' => round(($result[$code]['credit'] ?? 0.0) + (float) $line->credit_amount, 2)];
    }

    return $result;
}

function backdatedReceipt(object $test, StockItem $item, string $date, float $quantity = 1.0): void
{
    app(DoubleEntryMovementServiceInterface::class)->executeTransfer(new StockTransferDTO(
        stockItemId: (string) $item->id,
        sourceBinId: null,
        destinationBinId: (string) $test->bin->id,
        quantity: $quantity,
        movementType: 'receipt',
        customUnitCost: 5.0,
        executedAt: $date,
    ));
}

test('closing a month freezes the valuation per item and posts the closing journal on the Italian OIC accounts', function (): void {
    $response = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated();

    $closing = $response->json('data.0');
    expect($closing['period'])->toBe($this->period)
        ->and($closing['status'])->toBe('closed')
        ->and($closing['accounting_standard'])->toBe('oic')
        ->and($closing['items_count'])->toBe(1)
        ->and($closing['total_quantity'])->toBe('10.0000')
        ->and($closing['total_valuation'])->toBe('50.00')
        ->and($closing['period_end'])->toBe($this->periodEnd->toDateString())
        ->and((float) $closing['ledger']['adjustment'] + (float) $closing['ledger']['inventory_balance'])->toBe(50.0);

    $lines = closingJournalLines($closing['ledger']['journal_entry_id']);
    $adjustment = (float) $closing['ledger']['adjustment'];

    // Merci (20.01) is debited and the variation of inventories (50.04) credited by what the ledger was missing.
    expect($lines['20.01']['debit'])->toBe($adjustment)->and($lines['50.04']['credit'])->toBe($adjustment);

    $detail = $this->getJson("/api/v1/inventory/period-closings/{$closing['id']}")->assertOk()->json('data');
    expect($detail['lines'])->toHaveCount(1)
        ->and($detail['lines'][0]['sku'])->toBe($this->item->sku)
        ->and($detail['lines'][0]['total_valuation'])->toBe('50.00')
        ->and($detail['lines'][0]['unit_cost'])->toBe('5.0000');
});

test('a Swiss tenant is closed on the KMU accounts', function (): void {
    $this->tenant->forceFill(['country' => 'CH'])->save();

    $closing = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated()->json('data.0');
    $lines = closingJournalLines($closing['ledger']['journal_entry_id']);

    expect($closing['accounting_standard'])->toBe('kmu')
        ->and($lines['1200']['debit'])->toBe((float) $closing['ledger']['adjustment'])
        ->and($lines['4900']['credit'])->toBe((float) $closing['ledger']['adjustment']);
});

test('a valuation that is already booked in the ledger posts no journal', function (): void {
    $first = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated()->json('data.0');
    $reopened = $this->postJson("/api/v1/inventory/period-closings/{$first['id']}/reopen", ['reason' => 'Check without changes'])->assertOk()->json('data');
    expect($reopened['status'])->toBe('reopened');

    // Closing again with nothing changed: the closing entry is already in the ledger, so the difference is zero.
    $second = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated()->json('data.0');

    expect($second['version'])->toBe(2)
        ->and($second['ledger']['adjustment'])->toBe('0.00')
        ->and(JournalEntry::query()->where('source_document_type', 'inventory_revaluation')->count())->toBe(1);
});

test('a period that has not ended, is already closed or is malformed is refused', function (): void {
    $this->postJson('/api/v1/inventory/period-closings', ['period' => now()->addMonth()->format('Y-m')])->assertStatus(422);
    $this->postJson('/api/v1/inventory/period-closings', ['period' => '2026-13'])->assertStatus(422)->assertJsonValidationErrors('period');
    $this->postJson('/api/v1/inventory/period-closings', [])->assertStatus(422)->assertJsonValidationErrors('period');

    $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated();
    $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period, 'warehouse_id' => $this->warehouse->id])->assertStatus(422);
    $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertOk()->assertJsonPath('data', []);
});

test('movements dated inside a closed period are refused while current ones still go through', function (): void {
    $inside = $this->periodStart->addDays(10)->toDateString();
    backdatedReceipt($this, $this->item, $inside);
    $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated();

    expect(fn () => backdatedReceipt($this, $this->item, $inside))
        ->toThrow(StockRuleViolation::class, "Inventory period {$this->period}")
        ->and(fn () => backdatedReceipt($this, $this->item, $this->periodEnd->toDateString()))
        ->toThrow(StockRuleViolation::class);

    backdatedReceipt($this, $this->item, now()->toDateString());
    expect(true)->toBeTrue();
});

test('a valuation change dated inside a closed period is refused and one after it is not', function (): void {
    $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated();
    $revaluation = app(InventoryRevaluationService::class);

    expect(fn () => $revaluation->resolvePostingDate($this->tenantId, null, $this->periodEnd->toDateString()))
        ->toThrow(StockRuleViolation::class, 'valuation change');

    expect($revaluation->resolvePostingDate($this->tenantId, null, $this->periodEnd->addDay()->toDateString()))->toBe($this->periodEnd->addDay()->toDateString());
});

test('reopening needs the permission and a reason, is audited and lifts the block', function (): void {
    $audit = Mockery::spy(AuditLedgerInterface::class);
    app()->instance(AuditLedgerInterface::class, $audit);
    $closing = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated()->json('data.0');

    $this->postJson("/api/v1/inventory/period-closings/{$closing['id']}/reopen", [])->assertStatus(422)->assertJsonValidationErrors('reason');

    // A member without the permission can read but not reopen or close.
    $member = Fx::memberOf($this->tenant, 'member', []);
    Fx::activate($this->tenant, $member);
    $this->getJson('/api/v1/inventory/period-closings')->assertOk();
    $this->postJson("/api/v1/inventory/period-closings/{$closing['id']}/reopen", ['reason' => 'Late supplier invoice'])->assertForbidden();
    $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertForbidden();

    // The permission is enough on its own, a tenant admin role is not required.
    $closer = Fx::memberOf($this->tenant, 'member', ['inventory.period.reopen']);
    Fx::activate($this->tenant, $closer);
    $reopened = $this->postJson("/api/v1/inventory/period-closings/{$closing['id']}/reopen", ['reason' => 'Late supplier invoice'])->assertOk()->json('data');

    expect($reopened['status'])->toBe('reopened')
        ->and($reopened['reopen_reason'])->toBe('Late supplier invoice')
        ->and($reopened['reopened_by'])->toBe((string) $closer->id)
        ->and(fn () => backdatedReceipt($this, $this->item, $this->periodStart->addDays(3)->toDateString()))->not->toThrow(StockRuleViolation::class);

    $audit->shouldHaveReceived('record')->withArgs(static fn (string $action): bool => $action === 'reopened')->once();
    $audit->shouldHaveReceived('record')->withArgs(static fn (string $action): bool => $action === 'closed')->once();

    $this->postJson("/api/v1/inventory/period-closings/{$closing['id']}/reopen", ['reason' => 'Reopened twice'])->assertStatus(422);
});

test('closing again after a reopening posts only the difference and keeps one row per period', function (): void {
    $first = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated()->json('data.0');
    $this->postJson("/api/v1/inventory/period-closings/{$first['id']}/reopen", ['reason' => 'Missed receipt'])->assertOk();

    backdatedReceipt($this, $this->item, $this->periodStart->addDays(5)->toDateString(), 5.0);
    $second = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated()->json('data.0');

    expect($second['id'])->toBe($first['id'])
        ->and($second['version'])->toBe(2)
        ->and($second['total_valuation'])->toBe('75.00')
        ->and($second['ledger']['adjustment'])->toBe('25.00')
        ->and(InventoryPeriodClosing::query()->where('period', $this->period)->count())->toBe(1)
        ->and(JournalEntry::query()->where('source_document_type', 'inventory_revaluation')->count())->toBe(2);
});

test('an earlier period cannot be reopened while a later one of the warehouse is closed', function (): void {
    $earlier = CarbonImmutable::create((int) $this->periodStart->format('Y'), (int) $this->periodStart->format('m'), 1)->subMonth();
    InventoryPeriodClosing::create([
        'warehouse_id' => $this->warehouse->id, 'period' => $earlier->format('Y-m'), 'period_start' => $earlier->toDateString(), 'period_end' => $earlier->endOfMonth()->toDateString(),
        'status' => 'closed', 'closed_at' => now(),
    ]);
    $later = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period])->assertCreated()->json('data.0');
    $earlierId = InventoryPeriodClosing::query()->where('period', $earlier->format('Y-m'))->value('id');

    $this->postJson("/api/v1/inventory/period-closings/{$earlierId}/reopen", ['reason' => 'Correct the older month'])->assertStatus(422);
    $this->postJson("/api/v1/inventory/period-closings/{$later['id']}/reopen", ['reason' => 'Correct the newer month'])->assertOk();
    $this->postJson("/api/v1/inventory/period-closings/{$earlierId}/reopen", ['reason' => 'Correct the older month'])->assertOk();
});

test('the ledger is reconciled only when every active warehouse of the tenant is closed', function (): void {
    ['warehouse' => $second, 'bin' => $secondBin] = Fx::warehouseWithBin($this->tenantId);
    $other = Fx::item($this->tenantId, 'weighted_average');
    Fx::receive($other, $secondBin, 4, 10.00);

    $firstClosing = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period, 'warehouse_id' => $this->warehouse->id])->assertCreated()->json('data.0');
    expect($firstClosing['ledger']['journal_entry_id'])->toBeNull()->and($firstClosing['ledger']['inventory_balance'])->toBeNull();

    $secondClosing = $this->postJson('/api/v1/inventory/period-closings', ['period' => $this->period, 'warehouse_id' => $second->id])->assertCreated()->json('data.0');
    $journal = closingJournalLines($secondClosing['ledger']['journal_entry_id']);

    // 50.00 + 40.00 against a ledger without inventory postings.
    expect((float) $secondClosing['ledger']['adjustment'] + (float) $secondClosing['ledger']['inventory_balance'])->toBe(90.0)
        ->and($journal['20.01']['debit'])->toBe((float) $secondClosing['ledger']['adjustment']);

    $this->getJson("/api/v1/inventory/period-closings/{$firstClosing['id']}")->assertOk()->assertJsonPath('data.ledger.journal_entry_id', $secondClosing['ledger']['journal_entry_id']);
});

test('closings of another company neither show up nor block this company', function (): void {
    $foreign = Tenant::create(['name' => 'Altra', 'legal_name' => 'Altra SA', 'country' => 'IT', 'default_currency' => 'EUR']);
    $closing = InventoryPeriodClosing::withoutGlobalScopes()->create([
        'tenant_id' => $foreign->id, 'warehouse_id' => (string) Str::uuid(), 'period' => $this->period, 'period_start' => $this->periodStart->toDateString(),
        'period_end' => $this->periodEnd->toDateString(), 'status' => 'closed', 'closed_at' => now(),
    ]);

    $this->getJson('/api/v1/inventory/period-closings')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson("/api/v1/inventory/period-closings/{$closing->id}")->assertNotFound();
    $this->postJson("/api/v1/inventory/period-closings/{$closing->id}/reopen", ['reason' => 'Not mine to reopen'])->assertNotFound();

    backdatedReceipt($this, $this->item, $this->periodStart->addDays(2)->toDateString());
    expect(true)->toBeTrue();
});

test('the artisan command closes the previous month for every tenant and refuses a malformed period', function (): void {
    $this->artisan('inventory:close-period', ['period' => $this->period, '--tenant' => [$this->tenantId]])->assertSuccessful();

    expect(InventoryPeriodClosing::query()->where('period', $this->period)->where('status', 'closed')->count())->toBe(1);

    // Idempotent: the warehouse is already closed.
    $this->artisan('inventory:close-period', ['period' => $this->period, '--tenant' => [$this->tenantId]])->assertSuccessful();
    expect(InventoryPeriodClosing::query()->where('period', $this->period)->count())->toBe(1);

    $this->artisan('inventory:close-period', ['period' => '2026-99'])->assertExitCode(2);
});

test('the monthly closing is scheduled', function (): void {
    $console = (string) file_get_contents(base_path('routes/console.php'));

    expect($console)->toContain("Schedule::command('inventory:close-period')->monthlyOn(1, '02:30')->withoutOverlapping()->onOneServer()");
});
