<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\SupplierPortalUser;

/**
 * A person of a supplier organisation on the portal. Never carries the second factor secret.
 *
 * @mixin SupplierPortalUser
 */
final class PortalUserResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'supplier_id' => $this->supplier_id,
            'name' => $this->name,
            'email' => $this->email,
            'org_role' => $this->org_role,
            'status' => $this->status,
            'locale' => $this->locale,
            'two_factor_enabled' => $this->two_factor_enabled,
            'two_factor_method' => $this->two_factor_method,
            'invited_at' => $this->invited_at?->toIso8601String(),
            'suspended_at' => $this->suspended_at?->toIso8601String(),
            'last_login_at' => $this->last_login_at?->toIso8601String(),
            'last_login_ip' => $this->last_login_ip,
        ];
    }
}
