<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NotaryVertical\Models\EscrowDeposit;

/**
 * @mixin EscrowDeposit
 */
final class EscrowResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dossier_id' => $this->dossier_id,
            'amount' => $this->amount,
            'beneficiary' => $this->beneficiary,
            'beneficiary_iban' => $this->beneficiary_iban,
            'status' => $this->status->value,
            'clean_transcription_verified_at' => $this->clean_transcription_verified_at?->toIso8601String(),
            'released_at' => $this->released_at?->toIso8601String(),
            'interest_accrued' => $this->interest_accrued,
        ];
    }
}
