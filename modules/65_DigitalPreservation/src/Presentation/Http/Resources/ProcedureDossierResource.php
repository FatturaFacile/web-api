<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Presentation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationProcedureDossier;

/**
 * @mixin PreservationProcedureDossier
 */
final class ProcedureDossierResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'version' => $this->version,
            'title' => $this->title,
            'organisation_description' => $this->organisation_description,
            'responsibilities' => $this->responsibilities,
            'process_description' => $this->process_description,
            'technical_description' => $this->technical_description,
            'security_measures' => $this->security_measures,
            'periodic_check_policy' => $this->periodic_check_policy,
            'valid_from' => $this->valid_from->toDateString(),
            'status' => $this->status->value,
            'content_sha256' => $this->content_sha256,
            'approved_by' => $this->approved_by,
            'approved_at' => $this->approved_at?->toIso8601String(),
        ];
    }
}
