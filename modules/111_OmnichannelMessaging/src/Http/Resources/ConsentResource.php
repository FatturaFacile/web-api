<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OmnichannelMessaging\Models\OmnichannelContactConsent;

/**
 * @mixin OmnichannelContactConsent
 */
final class ConsentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contact_id' => $this->contact_id,
            'phone_e164' => $this->phone_e164,
            'channel_type' => $this->channel_type,
            'utility_opt_in' => $this->utility_opt_in,
            'marketing_opt_in' => $this->marketing_opt_in,
            'opted_out_at' => $this->opted_out_at?->toIso8601String(),
            'opt_out_reason' => $this->opt_out_reason,
            'consent_source' => $this->consent_source,
            'recorded_at' => $this->recorded_at->toIso8601String(),
        ];
    }
}
