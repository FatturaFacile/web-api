<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\PosTerminal\Models\PosOrder;
use Modules\PosTerminal\Models\PosZReport;
use Tests\Support\PosTerminalScenario;

uses(PosTerminalScenario::class);

beforeEach(function (): void {
    $this->posBoot();
    $this->terminal = $this->posTerminal();
    $this->session = $this->posOpenSession($this->terminal['id'], '100.00');
});

afterEach(fn () => app(TenantContext::class)->clear());

it('syncs an offline batch idempotently with a status per uuid', function (): void {
    $ok = $this->posOrder($this->session, [$this->posLine($this->widget, '2')], [['tender_type' => 'cash', 'amount' => '24.40']], ['issued_at' => '2027-06-15T09:00:00+00:00']);
    $bad = $this->posOrder($this->session, [$this->posLine($this->widget, '1')], [['tender_type' => 'cash', 'amount' => '1.00']], ['issued_at' => '2027-06-15T09:05:00+00:00']);
    $movement = ['client_offline_uuid' => (string) Str::uuid(), 'pos_session_id' => $this->session, 'type' => 'cash_in', 'amount' => '20.00'];

    $first = $this->postJson('/api/v1/pos-terminal/orders/sync', ['orders' => [$bad, $ok], 'cash_movements' => [$movement]])->assertOk()->json('data');
    $byUuid = collect($first['results'])->keyBy('client_offline_uuid');

    expect($byUuid[$ok['client_offline_uuid']]['status'])->toBe('synced')
        ->and($byUuid[$bad['client_offline_uuid']]['status'])->toBe('failed')
        ->and($byUuid[$bad['client_offline_uuid']]['code'])->toBe('payment_short')
        ->and($first['cash_movement_results'][0]['status'])->toBe('synced');

    $second = $this->postJson('/api/v1/pos-terminal/orders/sync', ['orders' => [$ok], 'cash_movements' => [$movement]])->assertOk()->json('data');
    expect($second['results'][0]['status'])->toBe('already_synced')
        ->and($second['cash_movement_results'][0]['status'])->toBe('already_synced')
        ->and($this->posStock($this->widget))->toBe(18.0);
});

it('flags stock sold beyond the on-hand quantity as a conflict without failing the batch', function (): void {
    $order = $this->posOrder($this->session, [$this->posLine($this->widget, '25')], [['tender_type' => 'cash', 'amount' => '305.00']]);

    $result = $this->postJson('/api/v1/pos-terminal/orders/sync', ['orders' => [$order]])->assertOk()->json('data.results.0');

    expect($result['status'])->toBe('conflict')->and($result['conflicts'][0]['code'])->toBe('insufficient_stock');
    expect(PosOrder::query()->where('client_offline_uuid', $order['client_offline_uuid'])->firstOrFail()->sync_conflict)->toBeTrue();
});

it('keeps a gift card sale made offline and reports the unredeemable card', function (): void {
    $order = $this->posOrder($this->session, [$this->posLine($this->widget)], [['tender_type' => 'gift_card', 'amount' => '12.20', 'gift_card_code' => 'UNKNOWN']]);

    $result = $this->postJson('/api/v1/pos-terminal/orders/sync', ['orders' => [$order]])->assertOk()->json('data.results.0');

    expect($result['status'])->toBe('conflict')->and($result['conflicts'][0]['code'])->toBe('gift_card_not_found');
});

it('rejects orders of a closing session', function (): void {
    $this->postJson("/api/v1/pos-terminal/sessions/{$this->session}/begin-closing")->assertOk()->assertJsonPath('data.status', 'closing_control');
    $order = $this->posOrder($this->session, [$this->posLine($this->widget)], [['tender_type' => 'cash', 'amount' => '12.20']]);

    $this->postJson('/api/v1/pos-terminal/orders/complete', $order)->assertUnprocessable()->assertJsonPath('code', 'session_not_open');
});

it('closes blind, computes the difference and posts a balanced prima nota', function (): void {
    foreach ([['2', 'cash'], ['1', 'card_eft']] as [$quantity, $tender]) {
        $gross = bcmul($quantity, '12.20', 2);
        $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($this->session, [$this->posLine($this->widget, $quantity)], [['tender_type' => $tender, 'amount' => $gross, 'cash_tendered' => $gross]]))->assertCreated();
    }

    $this->postJson("/api/v1/pos-terminal/sessions/{$this->session}/cash-movements", ['client_offline_uuid' => (string) Str::uuid(), 'type' => 'safe_drop', 'amount' => '20.00'])->assertCreated();
    $this->postJson("/api/v1/pos-terminal/sessions/{$this->session}/begin-closing")->assertOk()->assertJsonMissingPath('data.expected_closing_cash');

    // Expected: 100 float + 24.40 cash sales − 20 safe drop = 104.40; the cashier counts 104.00.
    $this->postJson("/api/v1/pos-terminal/sessions/{$this->session}/close", ['counted_closing_cash' => '104.00', 'denominations' => [['value' => '50.00', 'count' => 2], ['value' => '2.00', 'count' => 1]]])
        ->assertUnprocessable()->assertJsonPath('code', 'denomination_mismatch');

    $closed = $this->postJson("/api/v1/pos-terminal/sessions/{$this->session}/close", [
        'counted_closing_cash' => '104.00', 'denominations' => [['value' => '50.00', 'count' => 2], ['value' => '2.00', 'count' => 2]], 'notes' => 'Evening shift',
    ])->assertOk()->json('data');

    expect($closed['expected_closing_cash'])->toBe('104.40')
        ->and($closed['cash_difference_amount'])->toBe('-0.40')
        ->and($closed['session']['status'])->toBe('posted_to_gl')
        ->and($closed['z_report']['payload']['orders_count'])->toBe(2)
        ->and($closed['z_report']['payload']['gross_total'])->toBe('36.60')
        ->and($closed['z_report']['payload']['by_tender'])->toHaveCount(2)
        ->and($closed['journal_entry_id'])->not->toBeNull();

    $entry = JournalEntry::withoutGlobalScopes()->findOrFail($closed['journal_entry_id']);
    $lines = $entry->lines;
    expect(round((float) $lines->sum('debit_amount'), 2))->toBe(round((float) $lines->sum('credit_amount'), 2))
        ->and($lines->count())->toBeGreaterThanOrEqual(6);

    // Closing again returns the stored report, nothing is posted twice.
    $again = $this->postJson("/api/v1/pos-terminal/sessions/{$this->session}/close", ['counted_closing_cash' => '1'])->assertOk()->json('data');
    expect($again['z_report']['id'])->toBe($closed['z_report']['id'])
        ->and(PosZReport::query()->count())->toBe(1)
        ->and(JournalEntry::withoutGlobalScopes()->where('source_document_type', 'pos_session')->count())->toBe(1);

    $this->getJson('/api/v1/pos-terminal/z-reports?pos_terminal_id='.$this->terminal['id'])->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/pos-terminal/z-reports/'.$closed['z_report']['id'])->assertOk()->assertJsonPath('data.report_number', $closed['z_report']['report_number']);
    $this->getJson('/api/v1/pos-terminal/sessions/'.$this->session)->assertOk()->assertJsonPath('data.cash_difference_amount', '-0.40');
});
