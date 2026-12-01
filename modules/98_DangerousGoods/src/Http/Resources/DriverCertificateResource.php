<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DangerousGoods\Models\AdrDriverCertificate;

/**
 * @mixin AdrDriverCertificate
 */
final class DriverCertificateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'employee_id' => $this->employee_id,
            'driver_name' => $this->driver_name,
            'cfp_adr_number' => $this->cfp_adr_number,
            'cfp_adr_classes' => $this->cfp_adr_classes,
            'cfp_adr_expiry_date' => $this->cfp_adr_expiry_date->toDateString(),
            'is_expired' => $this->cfp_adr_expiry_date->isBefore(today()),
        ];
    }
}
