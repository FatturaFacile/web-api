<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PagoPaEbillHub\Models\EbillRecipientSubscription;

/**
 * @mixin EbillRecipientSubscription
 */
final class EbillSubscriptionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'customer_id' => $this->customer_id,
            'biller_profile_id' => $this->biller_profile_id,
            'ebill_account_id' => $this->ebill_account_id,
            'lookup_email' => $this->lookup_email,
            'lookup_uid' => $this->lookup_uid,
            'subscription_status' => $this->subscription_status->value,
            'standing_approval_active' => $this->standing_approval_active,
            'last_verified_at' => $this->last_verified_at?->toIso8601String(),
        ];
    }
}
