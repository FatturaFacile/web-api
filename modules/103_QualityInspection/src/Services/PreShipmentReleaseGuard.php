<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use Modules\Inventory\Contracts\ShipmentReleaseGuard;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\StockPickList;
use Modules\QualityInspection\Application\Commands\TriggerQualityInspectionCheckCommand;
use Modules\QualityInspection\Domain\Enums\TriggerStage;
use Modules\QualityInspection\Domain\Exceptions\QualityInspectionException;

/**
 * Mod 056 → quality: before a completed pick list is shipped, the mandatory pre-shipment inspections of the picked products are opened
 * (once) and the shipment is refused while any of them is pending, in progress or failed without a concession.
 */
final readonly class PreShipmentReleaseGuard implements ShipmentReleaseGuard
{
    public const string SourceType = 'pick_list';

    public function __construct(private InspectionService $inspections) {}

    public function assertCanShip(StockPickList $list): void
    {
        $picked = StockPickLine::query()->with('item')->where('stock_pick_list_id', $list->id)->where('quantity_picked', '>', 0)->get();

        foreach ($picked->groupBy(static fn (StockPickLine $line): string => (string) $line->item?->product_id) as $productId => $lines) {
            $this->inspections->trigger(new TriggerQualityInspectionCheckCommand(
                stage: TriggerStage::PRE_SHIPMENT,
                productId: $productId === '' ? null : $productId,
                quantity: (float) $lines->sum(static fn (StockPickLine $line): float => (float) $line->quantity_picked),
                sourceType: self::SourceType,
                sourceId: (string) $list->id,
                sourceReference: $list->pick_list_number,
            ));
        }

        $blocking = $this->inspections->blocking(self::SourceType, (string) $list->id);

        if ($blocking->isNotEmpty()) {
            throw QualityInspectionException::because('shipment_blocked_by_inspection', ['inspections' => $blocking->pluck('number')->values()->all()], 409);
        }
    }
}
