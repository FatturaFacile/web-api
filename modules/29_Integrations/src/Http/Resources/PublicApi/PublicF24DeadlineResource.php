<?php

declare(strict_types=1);

namespace Modules\Integrations\Http\Resources\PublicApi;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Treasury\Models\F24Delegation;

/**
 * @mixin F24Delegation
 */
final class PublicF24DeadlineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'payment_date' => $this->payment_date?->toDateString(),
            'overdue' => $this->payment_date !== null && $this->payment_date->lt(now()->startOfDay()),
            'status' => $this->status,
            'taxpayer' => $this->taxpayer_name,
            'total_debit' => (string) $this->total_debit,
            'total_credit' => (string) $this->total_credit,
            'total_payable' => (string) $this->total_payable,
        ];
    }
}
