<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\RmaEngine\Models\RmaPolicy;

/**
 * @mixin RmaPolicy
 */
final class RmaPolicyResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'legal_entity_id' => $this->legal_entity_id,
            'fiscal_country' => $this->fiscal_country->value,
            'return_window_days' => $this->return_window_days,
            'warranty_months' => $this->warranty_months,
            'restocking_fee_percent' => $this->restocking_fee_percent,
            'default_carrier_code' => $this->default_carrier_code,
            'require_lot_match' => $this->require_lot_match,
            'is_active' => $this->is_active,
        ];
    }
}
