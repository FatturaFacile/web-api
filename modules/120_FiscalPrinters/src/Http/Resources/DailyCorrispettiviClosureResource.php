<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;

/**
 * A daily Z closure. The Z report XML is downloaded from its own endpoint, not carried here.
 *
 * @mixin DailyCorrispettiviClosure
 */
final class DailyCorrispettiviClosureResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'fiscal_device_id' => $this->fiscal_device_id,
            'device' => $this->whenLoaded('device', fn (): array => ['id' => $this->device->id, 'name' => $this->device->name]),
            'closure_date' => $this->closure_date->toDateString(),
            'z_report_number' => $this->z_report_number,
            'receipts_count' => $this->receipts_count,
            'voids_count' => $this->voids_count,
            'returns_count' => $this->returns_count,
            'total_cash' => $this->total_cash,
            'total_electronic_payment' => $this->total_electronic_payment,
            'total_amount' => $this->total_amount,
            'total_vat_breakdown' => $this->total_vat_breakdown_json ?? [],
            'ade_transmission_id' => $this->ade_transmission_id,
            'transmission_status' => $this->transmission_status->value,
            'rejection_reason' => $this->rejection_reason,
            'corrispettivi_register_entry_id' => $this->corrispettivi_register_entry_id,
            'journal_entry_id' => $this->journal_entry_id,
            'closed_by_user_id' => $this->closed_by_user_id,
            'closed_at' => $this->closed_at?->toIso8601String(),
        ];
    }
}
