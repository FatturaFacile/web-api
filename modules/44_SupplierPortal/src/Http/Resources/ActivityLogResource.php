<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\SupplierActivityLog;

/**
 * @mixin SupplierActivityLog
 */
final class ActivityLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'supplier_id' => $this->supplier_id,
            'actor_type' => (string) $this->actor_type,
            'actor_id' => $this->actor_id,
            'action' => (string) $this->action,
            'subject_type' => $this->subject_type,
            'subject_id' => $this->subject_id,
            'ip_address' => $this->ip_address,
            'user_agent' => $this->user_agent,
            'diff' => $this->diff,
            'created_at' => $this->created_at->toIso8601String(),
        ];
    }
}
