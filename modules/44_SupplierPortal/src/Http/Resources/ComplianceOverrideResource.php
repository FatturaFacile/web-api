<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\ComplianceOverride;

/**
 * An emergency override of the compliance block of a supplier.
 *
 * @mixin ComplianceOverride
 */
final class ComplianceOverrideResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'supplier_id' => $this->supplier_id,
            'scope' => $this->scope,
            'reason' => $this->reason,
            'granted_by' => $this->granted_by,
            'granted_at' => $this->granted_at->toIso8601String(),
            'expires_at' => $this->expires_at->toIso8601String(),
            'revoked_at' => $this->revoked_at?->toIso8601String(),
            'revoked_by' => $this->revoked_by,
            'revoke_reason' => $this->revoke_reason,
            'is_active' => $this->isActive(),
            'use_count' => $this->use_count,
            'last_used_at' => $this->last_used_at?->toIso8601String(),
        ];
    }
}
