<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Intents;

use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockQuant;
use Modules\VoiceAssistants\Application\Services\VoiceEntityFinder;
use Modules\VoiceAssistants\Application\Support\IntentResult;
use Modules\VoiceAssistants\Application\Support\SpokenValue;
use Modules\VoiceAssistants\Application\Support\VoiceExecutionContext;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;

/**
 * Real-time stock of an item by code, barcode or name, with the bins that hold it (Mod 051). Available is on hand minus reserved.
 */
final class CheckItemStockAvailabilityIntentHandler extends AbstractVoiceIntentHandler
{
    public function __construct(private readonly VoiceEntityFinder $finder) {}

    public function intent(): VoiceIntent
    {
        return VoiceIntent::CheckItemStockAvailability;
    }

    public function handle(VoiceExecutionContext $context): IntentResult
    {
        $executed = StockQuant::class.'::query';
        $query = $context->slotString('item');

        if ($query === null) {
            return $this->ask('stock.ask_item', $executed, 'item_missing');
        }

        $items = $this->finder->stockItems($query);

        if ($items->isEmpty()) {
            return $this->ask('stock.item_not_found', $executed, 'item_not_found', ['query' => $query]);
        }

        if ($items->count() > 1) {
            return $this->ask('stock.item_ambiguous', $executed, 'item_ambiguous', $this->candidateParams($items, static fn (object $item): string => (string) $item->name));
        }

        /** @var StockItem $item */
        $item = $items->first();
        $quants = StockQuant::query()->with('bin')->where('stock_item_id', $item->id)->get();

        $onHand = (float) $quants->sum(static fn (StockQuant $quant): float => (float) $quant->quantity_on_hand);
        $reserved = (float) $quants->sum(static fn (StockQuant $quant): float => (float) $quant->quantity_reserved);
        $available = max(0.0, $onHand - $reserved);

        $bins = $quants
            ->filter(static fn (StockQuant $quant): bool => (float) $quant->quantity_on_hand > 0 && $quant->bin !== null)
            ->groupBy('warehouse_bin_id')
            ->map(static fn ($group): array => ['bin' => (string) $group->first()->bin->code, 'quantity' => round((float) $group->sum(static fn (StockQuant $quant): float => (float) $quant->quantity_on_hand), 4)])
            ->sortByDesc('quantity')
            ->values();

        $data = [
            'stock_item_id' => (string) $item->id,
            'sku' => (string) $item->sku,
            'name' => (string) $item->name,
            'uom' => (string) $item->uom,
            'on_hand' => round($onHand, 4),
            'reserved' => round($reserved, 4),
            'available' => round($available, 4),
            'locations' => $bins->take(5)->all(),
        ];

        $params = [
            'item' => (string) $item->name,
            'quantity' => SpokenValue::number($available),
            'uom' => (string) $item->uom,
            'reserved' => SpokenValue::number($reserved),
        ];

        if ($available <= 0.0) {
            return IntentResult::say('stock.none_available', $executed, $params, $data);
        }

        $top = $bins->first();

        if ($top === null) {
            return IntentResult::say('stock.available', $executed, $params, $data);
        }

        return IntentResult::say('stock.available_at', $executed, $params + ['location' => (string) $top['bin']], $data);
    }
}
