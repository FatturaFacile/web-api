<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiEchelonInventory\Models\ConsortiumMember;

/**
 * @mixin ConsortiumMember
 */
final class ConsortiumMemberResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'consortium_id' => $this->consortium_id,
            'consortium_code' => $this->whenLoaded('consortium', fn (): ?string => $this->consortium?->code),
            'consortium_name' => $this->whenLoaded('consortium', fn (): ?string => $this->consortium?->name),
            'member_tenant_id' => $this->member_tenant_id,
            'member_name' => $this->whenLoaded('memberTenant', fn (): ?string => $this->memberTenant?->name),
            'status' => $this->status,
            'share_pct' => $this->share_pct,
            'is_coordinator' => $this->is_coordinator,
            'invited_at' => $this->invited_at?->toIso8601String(),
            'consented_at' => $this->consented_at?->toIso8601String(),
            'withdrawn_at' => $this->withdrawn_at?->toIso8601String(),
        ];
    }
}
