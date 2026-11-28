<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\FarrierLog;

/**
 * @mixin FarrierLog
 */
final class FarrierLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dossier_id' => $this->dossier_id,
            'performed_on' => $this->performed_on->toDateString(),
            'service_type' => $this->service_type->value,
            'interval_weeks' => $this->interval_weeks,
            'next_due_date' => $this->next_due_date->toDateString(),
            'farrier_name' => $this->farrier_name,
            'notes' => $this->notes,
            'fee_net' => (string) $this->fee_net,
        ];
    }
}
