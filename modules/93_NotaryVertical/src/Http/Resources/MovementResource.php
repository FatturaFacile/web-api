<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NotaryVertical\Models\LedgerMovement;

/**
 * @mixin LedgerMovement
 */
final class MovementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dossier_id' => $this->dossier_id,
            'movement_type' => $this->movement_type->value,
            'bucket' => $this->bucket->value,
            'account' => $this->account->value,
            'direction' => $this->direction->value,
            'amount' => $this->amount,
            'value_date' => $this->value_date->toDateString(),
            'bank_reference' => $this->bank_reference,
            'counterparty' => $this->counterparty,
            'mui_submission_id' => $this->mui_submission_id,
            'escrow_deposit_id' => $this->escrow_deposit_id,
            'payment_group' => $this->payment_group,
            'notes' => $this->notes,
        ];
    }
}
