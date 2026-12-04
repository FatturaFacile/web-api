<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiDepositEntry;

/**
 * @mixin RtiDepositEntry
 */
final class DepositEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'entry_number' => $this->entry_number,
            'entry_type' => $this->entry_type->value,
            'entry_date' => $this->entry_date->toDateString(),
            'counterparty_type' => $this->counterparty_type->value,
            'counterparty_id' => $this->counterparty_id,
            'counterparty_name' => $this->resource->getAttribute('counterparty_name'),
            'rti_container_type_id' => $this->rti_container_type_id,
            'container_type' => $this->whenLoaded('type', fn (): array => ['id' => $this->type?->id, 'code' => $this->type?->code, 'name' => $this->type?->name]),
            'movement_id' => $this->movement_id,
            'settles_entry_id' => $this->settles_entry_id,
            'quantity' => $this->quantity,
            'unit_amount' => $this->unit_amount,
            'amount' => $this->amount,
            'currency' => $this->currency,
            'vat_regime' => $this->vat_regime,
            'vat_nature' => $this->vat_nature,
            'vat_rate' => $this->vat_rate,
            'vat_amount' => $this->vat_amount,
            'billing_id' => $this->billing_id,
        ];
    }
}
