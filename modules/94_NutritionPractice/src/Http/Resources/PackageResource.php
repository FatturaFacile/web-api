<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NutritionPractice\Models\CarePackage;

/**
 * @mixin CarePackage
 */
final class PackageResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'nutrition_record_id' => $this->nutrition_record_id,
            'name' => $this->name,
            'follow_up_visits_included' => $this->follow_up_visits_included,
            'total_visits_count' => $this->total_visits_count,
            'used_visits_count' => $this->used_visits_count,
            'remaining_visits_count' => $this->remaining_visits_count,
            'total_price' => (float) $this->total_price,
            'currency' => $this->currency,
            'validity_expires_at' => $this->validity_expires_at?->toDateString(),
            'follow_up_interval_days' => $this->follow_up_interval_days,
            'next_recommended_visit_date' => $this->next_recommended_visit_date?->toDateString(),
            'reminder_channel' => $this->reminder_channel->value,
            'reminder_days_before' => $this->reminder_days_before,
            'last_reminder_sent_at' => $this->last_reminder_sent_at?->toIso8601String(),
            'status' => $this->status->value,
            'created_at' => $this->created_at?->toIso8601String(),
            'record' => $this->whenLoaded('record', fn () => ['id' => (string) $this->record->id, 'patient_name' => $this->record->patient_name]),
        ];
    }
}
