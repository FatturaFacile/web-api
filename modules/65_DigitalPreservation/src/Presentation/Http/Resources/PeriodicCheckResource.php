<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Presentation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationPeriodicCheck;

/**
 * @mixin PreservationPeriodicCheck
 */
final class PeriodicCheckResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'preservation_batch_id' => $this->preservation_batch_id,
            'check_type' => $this->check_type->value,
            'passed' => $this->passed,
            'files_checked' => $this->files_checked,
            'files_failed' => $this->files_failed,
            'details' => $this->details_json ?? (object) [],
            'performed_at' => $this->performed_at->toIso8601String(),
            'performed_by' => $this->performed_by,
        ];
    }
}
