<?php

declare(strict_types=1);

namespace Modules\Hse\Presentation\Http\Resources;

use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Hse\Application\Services\SafetyAppointmentService;
use Modules\Hse\Infrastructure\Models\SafetyAppointment;

/**
 * @property SafetyAppointment $resource
 */
final class SafetyAppointmentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $appointment = $this->resource;
        $today = CarbonImmutable::today();

        return [
            'id' => $appointment->id,
            'employee_id' => $appointment->employee_id,
            'role' => $appointment->role->value,
            'valid_from' => $appointment->valid_from->toDateString(),
            'valid_to' => $appointment->valid_to?->toDateString(),
            'appointing_document_reference' => $appointment->appointing_document_reference,
            'document_id' => $appointment->document_id,
            'notes' => $appointment->notes,
            'revoked_at' => $appointment->revoked_at?->toIso8601String(),
            'is_active' => $appointment->isActiveAt($today),
            'required_certificate_types' => array_map(static fn ($type): string => $type->value, $appointment->role->requiredCertificateTypes()),
            ...app(SafetyAppointmentService::class)->compliance($appointment, $today),
        ];
    }
}
