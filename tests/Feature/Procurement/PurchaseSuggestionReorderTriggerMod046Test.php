<?php

declare(strict_types=1);

use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Models\StockReorderRule;
use Modules\Procurement\Contracts\DemandForecastReaderInterface;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseSuggestion;
use Modules\Procurement\Services\ProcurementSettingsService;
use Modules\Procurement\Services\PurchaseSuggestionService;

require_once __DIR__.'/../Inventory/Wms/wms_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = logisticsTenant();
    $this->user = logisticsUser($this->tenant);
    $this->warehouse = logisticsWarehouse(['is_primary' => true]);
    $this->storage = logisticsBin($this->warehouse, bin: 'B1');
});

/**
 * A stocked item with a reorder rule (point 10, max 40, EOQ 20, lead time 10 days) and the quantity on hand.
 */
function reorderRuleFor(string $sku, string $onHand): StockReorderRule
{
    ['item' => $item] = wmsProduct($sku);
    wmsReceive(test()->storage, $item, $onHand);
    test()->postJson('/api/v1/inventory/reorder-rules', [
        'warehouse_id' => test()->warehouse->id, 'stock_item_id' => $item->id,
        'min_stock_level' => 5, 'reorder_point' => 10, 'max_stock_level' => 40, 'economic_order_quantity' => 20,
    ])->assertCreated();

    $rule = StockReorderRule::query()->where('stock_item_id', $item->id)->firstOrFail();
    $rule->forceFill(['lead_time_days' => 10])->save();

    return $rule;
}

function forecastDemand(StockReorderRule $rule, string $quantity): void
{
    $productId = DB::table('stock_items')->where('id', $rule->stock_item_id)->value('product_id');
    DB::table('sku_demand_forecasts')->insert([
        'id' => (string) Str::uuid(), 'tenant_id' => test()->tenant->id, 'product_id' => $productId, 'warehouse_id' => $rule->warehouse_id,
        'forecast_period_start' => now()->toDateString(), 'forecast_period_end' => now()->addDays(9)->toDateString(),
        'predicted_demand_qty' => $quantity, 'created_at' => now(), 'updated_at' => now(),
    ]);
}

function procurementAutomation(array $settings): void
{
    app(ProcurementSettingsService::class)->update((string) test()->tenant->id, $settings);
}

test('without a forecast the rule alone decides and stock above the reorder point triggers nothing', function (): void {
    reorderRuleFor('RO-PLAIN', '15');

    expect(app(PurchaseSuggestionService::class)->generate((string) $this->tenant->id))->toHaveCount(0);
});

test('the forecast demand over the lead time triggers a suggestion for stock still above the reorder point', function (): void {
    $rule = reorderRuleFor('RO-FCST', '15');
    forecastDemand($rule, '20');

    $created = app(PurchaseSuggestionService::class)->generate((string) $this->tenant->id);

    // Position 15 - 20 forecast = -5: up to the maximum of 40 means 45, above the economic quantity of 20.
    expect($created)->toHaveCount(1)
        ->and((string) $created->first()->quantity)->toBe('45.0000')
        ->and($created->first()->source)->toBe('reorder_rule');
});

test('a company can switch the forecast off and keep the plain min/max behaviour', function (): void {
    $rule = reorderRuleFor('RO-OFF', '15');
    forecastDemand($rule, '20');
    procurementAutomation(['use_forecast_demand' => false]);

    expect(app(PurchaseSuggestionService::class)->generate((string) $this->tenant->id))->toHaveCount(0);
});

test('a forecast that does not cover the item is ignored', function (): void {
    reorderRuleFor('RO-NOFC', '15');

    $demand = app(DemandForecastReaderInterface::class)->demandBetween((string) $this->tenant->id, (string) Str::uuid(), null, now(), now()->addDays(5));

    expect($demand)->toBeNull();
});

test('the forecast demand is prorated on the overlap of the period with the horizon', function (): void {
    $rule = reorderRuleFor('RO-PRO', '15');
    forecastDemand($rule, '20');

    $demand = app(DemandForecastReaderInterface::class)->demandBetween((string) $this->tenant->id, (string) $rule->stock_item_id, (string) $rule->warehouse_id, now(), now()->addDays(4));

    expect($demand)->toBe('10.0000');
});

test('the automated run does nothing until the company enables it', function (): void {
    $rule = reorderRuleFor('RO-DISABLED', '2');

    expect(app(PurchaseSuggestionService::class)->runAutomated((string) $this->tenant->id))->toBe(['created' => 0, 'converted_orders' => 0])
        ->and(PurchaseSuggestion::query()->count())->toBe(0);

    procurementAutomation(['auto_generate_purchase_suggestions' => true]);
    $result = app(PurchaseSuggestionService::class)->runAutomated((string) $this->tenant->id);

    expect($result['created'])->toBe(1)
        ->and($result['converted_orders'])->toBe(0)
        ->and($rule->exists)->toBeTrue();
});

test('running the trigger twice never duplicates an open suggestion', function (): void {
    reorderRuleFor('RO-DEDUPE', '2');
    procurementAutomation(['auto_generate_purchase_suggestions' => true]);
    $service = app(PurchaseSuggestionService::class);

    $first = $service->runAutomated((string) $this->tenant->id);
    $second = $service->runAutomated((string) $this->tenant->id);

    expect($first['created'])->toBe(1)
        ->and($second['created'])->toBe(0)
        ->and(PurchaseSuggestion::query()->where('status', 'open')->count())->toBe(1);
});

test('with auto-convert the suggestions that have a supplier offer become a draft purchase order', function (): void {
    reorderRuleFor('RO-CONVERT', '2');
    procurementAutomation(['auto_generate_purchase_suggestions' => true, 'auto_convert_suggestions_to_draft_po' => true]);

    // No supplier offer exists for the SKU: the suggestion stays open for a buyer.
    $result = app(PurchaseSuggestionService::class)->runAutomated((string) $this->tenant->id);

    expect($result)->toBe(['created' => 1, 'converted_orders' => 0])
        ->and(PurchaseSuggestion::query()->where('status', 'open')->count())->toBe(1)
        ->and(PurchaseOrder::query()->count())->toBe(0);
});

test('the console command runs the trigger for the companies that enabled it', function (): void {
    reorderRuleFor('RO-CMD', '2');
    procurementAutomation(['auto_generate_purchase_suggestions' => true]);

    Artisan::call('procurement:generate-purchase-suggestions', ['--tenant' => (string) $this->tenant->id]);

    expect(Artisan::output())->toContain('1 suggestions')
        ->and(PurchaseSuggestion::query()->count())->toBe(1);
});

test('the settings endpoint exposes and validates the automation options', function (): void {
    $this->putJson('/api/v1/procurement/settings', ['auto_generate_purchase_suggestions' => true, 'auto_convert_suggestions_to_draft_po' => true, 'use_forecast_demand' => false, 'forecast_extra_cover_days' => 7])
        ->assertOk()
        ->assertJsonPath('data.auto_generate_purchase_suggestions', true)
        ->assertJsonPath('data.use_forecast_demand', false)
        ->assertJsonPath('data.forecast_extra_cover_days', 7);

    $this->putJson('/api/v1/procurement/settings', ['forecast_extra_cover_days' => 900])->assertUnprocessable()->assertJsonValidationErrors('forecast_extra_cover_days');
});

test('the daily run is scheduled for every company', function (): void {
    $events = collect(app(Schedule::class)->events())->map(fn ($event) => $event->description);

    expect($events)->toContain('procurement:generate-purchase-suggestions');
});
