<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrivateSecurityVigilance\Application\Services\ComplianceService;
use Modules\PrivateSecurityVigilance\Models\FirearmLicense;

/**
 * @mixin FirearmLicense
 */
final class LicenseResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $compliance = app(ComplianceService::class);

        return [
            'id' => (string) $this->id,
            'security_guard_id' => $this->security_guard_id,
            'document_type' => $this->document_type->value,
            'document_number' => $this->document_number,
            'issuing_authority' => $this->issuing_authority,
            'issue_date' => $this->issue_date?->toDateString(),
            'expiry_date' => $this->expiry_date->toDateString(),
            'grace_days' => (int) $this->grace_days,
            'attachment_path' => $this->attachment_path,
            'notes' => $this->notes,
            'verification_status' => $compliance->licenseStatus($this->resource)->value,
            'stored_status' => $this->verification_status->value,
            'days_remaining' => $compliance->daysRemaining($this->resource),
        ];
    }
}
