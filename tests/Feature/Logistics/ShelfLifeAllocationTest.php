<?php

declare(strict_types=1);

use App\Models\Contact;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\CustomerShelfLifeRule;
use Modules\Inventory\Models\StockItemCategory;
use Modules\Inventory\Services\FefoFifoAllocationEngine;
use Modules\Inventory\Services\ShelfLifeRuleResolver;

require_once __DIR__.'/fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->warehouse = logisticsWarehouse();
    $this->engine = app(FefoFifoAllocationEngine::class);
    $this->resolver = app(ShelfLifeRuleResolver::class);
    $this->today = CarbonImmutable::today();
});

function shelfLifeCustomer(string $name = 'Retail Chain'): Contact
{
    return Contact::factory()->create(['company_name' => $name, 'type' => 'client']);
}

/**
 * @param  array<string, mixed>  $attributes
 */
function shelfLifeRule(array $attributes): CustomerShelfLifeRule
{
    return CustomerShelfLifeRule::create($attributes + ['enforcement_mode' => 'hard_block', 'reference_date_type' => 'shipment_date', 'is_active' => true, 'priority' => 0]);
}

test('the most specific rule wins: customer and item, customer and category, customer, channel and item, channel', function (): void {
    $customer = shelfLifeCustomer();
    $item = logisticsItem();
    $channelOnly = shelfLifeRule(['sales_channel' => 'GDO', 'min_residual_days' => 10]);
    $channelItem = shelfLifeRule(['sales_channel' => 'GDO', 'stock_item_id' => $item->id, 'min_residual_days' => 20]);
    $customerAll = shelfLifeRule(['customer_id' => $customer->id, 'min_residual_days' => 30]);
    $customerCategory = shelfLifeRule(['customer_id' => $customer->id, 'stock_item_category_id' => $item->category_id, 'min_residual_days' => 40]);
    $customerItem = shelfLifeRule(['customer_id' => $customer->id, 'stock_item_id' => $item->id, 'min_residual_days' => 50]);

    expect($this->resolver->resolve($item, $customer->id, 'GDO')->ruleId)->toBe($customerItem->id);

    $customerItem->update(['is_active' => false]);
    expect($this->resolver->resolve($item, $customer->id, 'GDO')->ruleId)->toBe($customerCategory->id);

    $customerCategory->delete();
    expect($this->resolver->resolve($item, $customer->id, 'GDO')->ruleId)->toBe($customerAll->id);

    $customerAll->delete();
    expect($this->resolver->resolve($item, $customer->id, 'GDO')->ruleId)->toBe($channelItem->id);

    $channelItem->delete();
    expect($this->resolver->resolve($item, $customer->id, 'GDO')->ruleId)->toBe($channelOnly->id)
        ->and($this->resolver->resolve($item, null, 'HORECA')->source)->toBe('none');
});

test('the rule priority breaks a tie inside the same specificity tier', function (): void {
    $customer = shelfLifeCustomer();
    $item = logisticsItem();
    shelfLifeRule(['customer_id' => $customer->id, 'min_residual_days' => 10, 'priority' => 1]);
    $winner = shelfLifeRule(['customer_id' => $customer->id, 'min_residual_days' => 20, 'priority' => 5]);

    expect($this->resolver->resolve($item, $customer->id, null)->ruleId)->toBe($winner->id);
});

test('without a rule the item defaults apply', function (): void {
    $item = logisticsItem(['min_remaining_shelf_life_days' => 15, 'default_min_residual_percent' => 50]);

    $requirement = $this->resolver->resolve($item, null, null);

    expect($requirement->source)->toBe('item_default')
        ->and($requirement->minResidualDays)->toBe(15)
        ->and($requirement->minResidualPercent)->toBe(50.0);
});

test('fefo takes the earliest expiry first and splits a quantity across lots', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo']);
    $late = logisticsLot($item, ['expiration_date' => now()->addDays(120), 'received_at' => now()->subDays(40)]);
    $early = logisticsLot($item, ['expiration_date' => now()->addDays(20), 'received_at' => now()->subDays(1)]);
    $undated = logisticsLot($item, ['received_at' => now()->subDays(90)]);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '10', $late);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '4', $early);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B3'), $item, '10', $undated);

    $plan = $this->engine->plan($item, $this->warehouse, '9');

    expect($plan['strategy'])->toBe('fefo')
        ->and(array_column($plan['lines'], 'lot_number'))->toBe([$early->lot_number, $late->lot_number])
        ->and(array_column($plan['lines'], 'quantity'))->toBe(['4.0000', '5.0000'])
        ->and($plan['short'])->toBe('0.0000')
        ->and($plan['shortfall'])->toBeNull()
        ->and($plan['lines'][0]['traffic_light'])->toBe('yellow');
});

test('fefo breaks an expiry tie with the best-before date, then the receipt date', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo']);
    $sameExpiry = now()->addDays(60);
    $laterBestBefore = logisticsLot($item, ['expiration_date' => $sameExpiry, 'best_before_date' => now()->addDays(50), 'received_at' => now()->subDays(10)]);
    $earlierBestBefore = logisticsLot($item, ['expiration_date' => $sameExpiry, 'best_before_date' => now()->addDays(40), 'received_at' => now()->subDays(1)]);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '5', $laterBestBefore);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '5', $earlierBestBefore);

    $plan = $this->engine->plan($item, $this->warehouse, '5');

    expect($plan['lines'][0]['lot_id'])->toBe($earlierBestBefore->id);
});

test('fifo takes the oldest receipt first whatever the expiry', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fifo']);
    $older = logisticsLot($item, ['expiration_date' => now()->addDays(300), 'received_at' => now()->subDays(30)]);
    $newer = logisticsLot($item, ['expiration_date' => now()->addDays(10), 'received_at' => now()->subDays(2)]);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '5', $newer);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '5', $older);

    $plan = $this->engine->plan($item, $this->warehouse, '3');

    expect($plan['strategy'])->toBe('fifo')
        ->and($plan['lines'][0]['lot_id'])->toBe($older->id);
});

test('expired, blocked and quarantine-zone stock is never allocated and is counted by reason', function (): void {
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo']);
    $expired = logisticsLot($item, ['expiration_date' => now()->subDay()]);
    $blocked = logisticsLot($item, ['expiration_date' => now()->addDays(100), 'compliance_status' => 'blocked']);
    $good = logisticsLot($item, ['expiration_date' => now()->addDays(100)]);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '3', $expired);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '4', $blocked);
    logisticsQuant(logisticsBin($this->warehouse, 'scrap_expired', bin: 'S1'), $item, '5', $good);
    logisticsQuant(logisticsBin($this->warehouse, 'quarantine', bin: 'Q1'), $item, '6', $good);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B3'), $item, '2', $good);

    $plan = $this->engine->plan($item, $this->warehouse, '10');

    expect($plan['allocated'])->toBe('2.0000')
        ->and($plan['short'])->toBe('8.0000')
        ->and($plan['shortfall']['excluded']['expired'])->toBe('3.0000')
        ->and($plan['shortfall']['excluded']['lot_blocked'])->toBe('4.0000')
        ->and($plan['shortfall']['excluded']['restricted_zone'])->toBe('11.0000')
        ->and($plan['shortfall']['blocked_by_shelf_life'])->toBeFalse();
});

test('a customer minimum residual shelf life filters lots and the shortfall says the stock fails the agreement', function (): void {
    $customer = shelfLifeCustomer();
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo', 'shelf_life_days' => 100]);
    shelfLifeRule(['customer_id' => $customer->id, 'min_residual_percent' => 70, 'enforcement_mode' => 'hard_block']);
    $fresh = logisticsLot($item, ['production_date' => now()->subDays(10), 'expiration_date' => now()->addDays(90)]);
    $tired = logisticsLot($item, ['production_date' => now()->subDays(60), 'expiration_date' => now()->addDays(40)]);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B1'), $item, '5', $fresh);
    logisticsQuant(logisticsBin($this->warehouse, bin: 'B2'), $item, '5', $tired);

    $forCustomer = $this->engine->plan($item, $this->warehouse, '8', $customer->id);
    $anonymous = $this->engine->plan($item, $this->warehouse, '8');

    expect(array_column($forCustomer['lines'], 'lot_id'))->toBe([$fresh->id])
        ->and($forCustomer['allocated'])->toBe('5.0000')
        ->and($forCustomer['shortfall']['blocked_by_shelf_life'])->toBeTrue()
        ->and($forCustomer['shortfall']['excluded']['below_min_shelf_life'])->toBe('5.0000')
        ->and($forCustomer['shortfall']['physical_available'])->toBe('10.0000')
        ->and($forCustomer['shortfall']['compliant_available'])->toBe('5.0000')
        ->and($forCustomer['requirement']['source'])->toBe('rule')
        ->and($anonymous['allocated'])->toBe('8.0000');
});

test('the reference date of the rule moves the compliance check', function (): void {
    $customer = shelfLifeCustomer();
    $item = logisticsItem(['shelf_life_tracking_mode' => 'fefo']);
    shelfLifeRule(['customer_id' => $customer->id, 'min_residual_days' => 30]);
    $lot = logisticsLot($item, ['expiration_date' => now()->addDays(45)]);
    logisticsQuant(logisticsBin($this->warehouse), $item, '5', $lot);

    $today = $this->engine->plan($item, $this->warehouse, '5', $customer->id);
    $inTwoWeeks = $this->engine->plan($item, $this->warehouse, '5', $customer->id, null, $this->today->addDays(20));

    expect($today['allocated'])->toBe('5.0000')
        ->and($inTwoWeeks['allocated'])->toBe('0.0000')
        ->and($inTwoWeeks['shortfall']['blocked_by_shelf_life'])->toBeTrue();
});

test('the expiry floor of a rule turns percent and days into the first acceptable date', function (): void {
    $item = logisticsItem(['shelf_life_days' => 200]);
    $category = StockItemCategory::query()->findOrFail($item->category_id);
    $rule = shelfLifeRule(['stock_item_category_id' => $category->id, 'sales_channel' => 'GDO', 'min_residual_days' => 20, 'min_residual_percent' => 70]);

    $requirement = $this->resolver->resolve($item, null, 'GDO');

    expect($requirement->ruleId)->toBe($rule->id)
        ->and($this->resolver->expiryFloor($requirement, $item, $this->today))->toBe($this->today->addDays(140)->toDateString());
});
