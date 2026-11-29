<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\DiagnosticChecklist;

/**
 * A diagnostic checklist of one phase.
 *
 * @mixin DiagnosticChecklist
 */
final class ChecklistResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'phase' => $this->phase->value,
            'results' => $this->results,
            'battery_health_percent' => $this->battery_health_percent,
            'cosmetic_notes' => $this->cosmetic_notes,
            'bypassed' => $this->bypassed,
            'bypass_reason' => $this->bypass_reason,
            'completed_at' => $this->completed_at?->toIso8601String(),
        ];
    }
}
