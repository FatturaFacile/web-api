<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Picking;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Inventory\Models\StockItem;
use Modules\Wms\Models\WmsItemLogisticsProfile;

/**
 * A stock item with its logistic profile; built from ['item' => StockItem, 'profile' => WmsItemLogisticsProfile|null].
 */
final class ItemLogisticsProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var StockItem $item */
        $item = $this->resource['item'];
        /** @var WmsItemLogisticsProfile|null $profile */
        $profile = $this->resource['profile'];

        return [
            'stock_item_id' => $item->id,
            'sku' => $item->sku,
            'name' => $item->name,
            'weight_kg' => $item->weight_kg,
            'volume_m3' => $item->volume_m3,
            'length_cm' => $profile?->length_cm,
            'width_cm' => $profile?->width_cm,
            'height_cm' => $profile?->height_cm,
            'is_stackable' => $profile->is_stackable ?? true,
            'has_dimensions' => $profile?->length_cm !== null && $profile->width_cm !== null && $profile->height_cm !== null,
            'has_profile' => $profile !== null,
        ];
    }
}
