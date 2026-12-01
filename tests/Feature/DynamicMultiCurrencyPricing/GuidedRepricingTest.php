<?php

declare(strict_types=1);

use App\Models\PriceListItem;
use Enterprise\AuditLedger\Models\AuditLedgerEntry;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Collection;
use Illuminate\Testing\TestResponse;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorBreachProposal;

require_once __DIR__.'/FxPricingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fxpSetUp($this);
    // 100.00 and 50.00 EUR in the base list, standard costs 60 and 30 CHF; pegged at 0.95 with 5 % markup, Swiss 5 Rappen.
    $this->first = fxpProduct($this, 'R1', '60');
    $this->second = fxpProduct($this, 'R2', '30');
    $this->third = fxpProduct($this, 'R3', '20');
    $base = fxpBaseList($this, 'EUR', [$this->first->id => '100.00', $this->second->id => '50.00', $this->third->id => '10.00']);
    $this->list = fxpList($this, ['peg_source_type' => 'BASE_PRICE_LIST', 'base_price_list_id' => (string) $base->id]);
    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/items/generate', [])->assertOk()->assertJsonPath('data.created', 3);
    $this->override = CurrencyPriceListItem::query()->where('product_id', $this->third->id)->firstOrFail();
    $this->putJson(FXP_API.'/price-lists/'.$this->list->id.'/items/'.$this->override->id, ['unit_price' => '12.00'])->assertOk();
});

/**
 * @return Collection<string, array<string, mixed>>
 */
function fxpRows(TestResponse $response): Collection
{
    return collect($response->json('data.rows'))->keyBy('sku');
}

it('previews the repricing on a new rate: old price, new raw and rounded price, change and what happens to the overrides', function (): void {
    $response = $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice/preview', ['new_fx_rate' => '0.98'])->assertOk()
        ->assertJsonPath('data.currency_pair', 'EUR/CHF')
        ->assertJsonPath('data.current_fx_rate', '0.950000')
        ->assertJsonPath('data.new_fx_rate', '0.980000')
        ->assertJsonPath('data.deviation_pct', '3.1579')
        ->assertJsonPath('data.preserve_manual_overrides', true)
        ->assertJsonPath('data.summary.total', 3)
        ->assertJsonPath('data.summary.auto_updated', 2)
        ->assertJsonPath('data.summary.overrides_preserved', 1)
        ->assertJsonPath('data.summary.overrides_recalculated', 0);
    $rows = fxpRows($response);

    // 100 * 0.98 * 1.05 = 102.90 (on the grid); 50 * 0.98 * 1.05 = 51.45; the override of R3 stays at 12.00.
    expect($rows['R1'])->toMatchArray(['action' => 'UPDATE', 'old_price' => '99.7500', 'new_raw_price' => '102.9000', 'new_price' => '102.9000', 'delta_pct' => '3.1579', 'is_manual_override' => false])
        ->and($rows['R2'])->toMatchArray(['action' => 'UPDATE', 'old_price' => '49.9000', 'new_raw_price' => '51.4500', 'new_price' => '51.4500'])
        ->and($rows['R3'])->toMatchArray(['action' => 'KEEP_OVERRIDE', 'is_manual_override' => true, 'old_price' => '12.0000', 'new_price' => '12.0000', 'delta_pct' => '0.0000', 'calculated_price' => '10.3000', 'new_raw_price' => '10.2900']);
});

it('shows the margin before and after the repricing against the cost at today\'s spot rate', function (): void {
    $rows = fxpRows($this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice/preview', ['new_fx_rate' => '0.98'])->assertOk());

    // R1 cost 60 CHF: (99.75 - 60) / 99.75 = 39.8496 % before, (102.90 - 60) / 102.90 = 41.6910 % after.
    expect($rows['R1']['margin_before_pct'])->toBe('39.8496')->and($rows['R1']['margin_after_pct'])->toBe('41.6910')->and($rows['R1']['required_min_margin_pct'])->toBe('10.0000')->and($rows['R1']['margin_breach_after'])->toBeFalse();
});

it('flags the items whose margin falls below the minimum after a cheaper rate', function (): void {
    $response = $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice/preview', ['new_fx_rate' => '0.55'])->assertOk();
    $rows = fxpRows($response);

    // 100 * 0.55 * 1.05 = 57.75 < cost 60 CHF.
    expect($rows['R1']['new_price'])->toBe('57.7500')->and($rows['R1']['margin_breach_after'])->toBeTrue()->and($rows['R1']['margin_after_pct'])->toBe('-3.8961')
        ->and($response->json('data.summary.margin_breaches_after'))->toBeGreaterThanOrEqual(1);
});

it('offers to recalculate the manual overrides too', function (): void {
    $response = $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice/preview', ['new_fx_rate' => '0.98', 'preserve_manual_overrides' => false])->assertOk()
        ->assertJsonPath('data.summary.auto_updated', 2)->assertJsonPath('data.summary.overrides_preserved', 0)->assertJsonPath('data.summary.overrides_recalculated', 1);

    expect(fxpRows($response)['R3'])->toMatchArray(['action' => 'RECALCULATE_OVERRIDE', 'old_price' => '12.0000', 'new_price' => '10.3000']);
});

it('previews on the latest spot rate of the FX source when no rate is typed', function (): void {
    fxpRate('EUR', 'CHF', '0.9700', '2027-03-01');

    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice/preview', [])->assertOk()->assertJsonPath('data.new_fx_rate', '0.970000')->assertJsonPath('data.deviation_pct', '2.1053');
});

it('refuses to preview without a rate when none is available', function (): void {
    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice/preview', [])->assertUnprocessable()->assertJsonPath('code', 'fx_rate_unavailable');
});

it('applies the repricing: new prices, new pegged and reference rate, reset streak, applied proposals, overrides kept', function (): void {
    $rule = fxpCorridor($this->list);
    $rule->update(['current_breach_streak_days' => 3, 'last_breach_direction' => 'ABOVE_UPPER']);
    $proposal = FxCorridorBreachProposal::query()->create([
        'currency_price_list_id' => $this->list->id, 'fx_corridor_rule_id' => $rule->id, 'detected_spot_rate' => '0.98', 'reference_rate' => '0.95',
        'deviation_pct' => '3.1579', 'breach_days' => 3, 'status' => 'PENDING', 'proposed_new_fx_rate' => '0.98',
    ]);

    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice', ['new_fx_rate' => '0.98', 'preserve_manual_overrides' => true, 'proposal_id' => (string) $proposal->id])->assertOk()
        ->assertJsonPath('data.new_fx_rate', '0.980000')
        ->assertJsonPath('data.summary.auto_updated', 2)
        ->assertJsonPath('data.summary.overrides_preserved', 1)
        ->assertJsonPath('data.price_list.pegged_fx_rate', '0.980000')
        ->assertJsonPath('data.price_list.corridor.reference_fx_rate', '0.980000')
        ->assertJsonPath('data.price_list.corridor.current_breach_streak_days', 0)
        ->assertJsonPath('data.price_list.corridor_status', 'IN_CORRIDOR')
        ->assertJsonPath('data.price_list.pending_proposal', null);

    $prices = CurrencyPriceListItem::query()->where('currency_price_list_id', $this->list->id)->get()->keyBy('product_id');

    expect($prices[$this->first->id]->unit_price)->toBe('102.9000')
        ->and($prices[$this->second->id]->unit_price)->toBe('51.4500')
        ->and($prices[$this->third->id]->unit_price)->toBe('12.0000')
        ->and($prices[$this->third->id]->is_manual_override)->toBeTrue()
        ->and($prices[$this->third->id]->calculated_raw_price)->toBe('10.2900')
        ->and($prices[$this->first->id]->last_synced_fx_rate)->toBe('0.980000')
        ->and($rule->refresh()->last_breach_direction)->toBeNull()
        ->and($proposal->refresh()->status->value)->toBe('APPLIED')
        ->and($proposal->reviewed_by_user_id)->toBe((string) $this->actor->id)
        ->and($proposal->reviewed_at)->not->toBeNull()
        ->and($this->list->refresh()->last_repriced_at)->not->toBeNull();
});

it('publishes the new prices to the standard price list quotes and orders use', function (): void {
    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice', ['new_fx_rate' => '0.98'])->assertOk();
    $published = (string) $this->list->refresh()->published_price_list_id;

    expect((float) PriceListItem::query()->where('price_list_id', $published)->where('product_id', $this->first->id)->value('price'))->toBe(102.9)
        ->and((float) PriceListItem::query()->where('price_list_id', $published)->where('product_id', $this->third->id)->value('price'))->toBe(12.0);
});

it('recalculates the manual overrides when asked, and clears their flag', function (): void {
    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice', ['new_fx_rate' => '0.98', 'preserve_manual_overrides' => false])->assertOk()->assertJsonPath('data.summary.overrides_recalculated', 1);

    $item = $this->override->refresh();

    expect($item->unit_price)->toBe('10.3000')->and($item->is_manual_override)->toBeFalse();
});

it('writes one audit entry for the whole repricing run', function (): void {
    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice', ['new_fx_rate' => '0.98', 'preserve_manual_overrides' => false])->assertOk();

    $entries = AuditLedgerEntry::query()->where('action', 'FX_REPRICED')->where('resource_id', $this->list->id)->get();

    expect($entries)->toHaveCount(1);
});

it('reprices only with the write permission and only within the company', function (): void {
    treasuryActor($this, 'sales');
    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice/preview', ['new_fx_rate' => '0.98'])->assertForbidden();
    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice', ['new_fx_rate' => '0.98'])->assertForbidden();

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice', ['new_fx_rate' => '0.98'])->assertNotFound();
    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/reprice', ['new_fx_rate' => '0'])->assertUnprocessable()->assertJsonValidationErrors('new_fx_rate');
});
