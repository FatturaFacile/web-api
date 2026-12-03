<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;

/**
 * @mixin ConsignmentAndApprovalStockAgreement
 */
final class AgreementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $open = $this->relationLoaded('lots')
            ? $this->lots->filter(static fn ($lot): bool => in_array($lot->status->value, LotStatus::openValues(), true))
            : collect();
        $partner = $this->relationLoaded('partner') ? $this->partner : null;

        return [
            'id' => $this->id,
            'agreement_number' => $this->agreement_number,
            'partner_id' => $this->partner_id,
            'partner_name' => $partner?->company_name ?: ($partner !== null ? trim((string) $partner->first_name.' '.(string) $partner->last_name) : null),
            'direction' => $this->direction->value,
            'agreement_type' => $this->agreement_type->value,
            'fiscal_jurisdiction' => $this->fiscal_jurisdiction->value,
            'virtual_logical_warehouse_id' => $this->virtual_logical_warehouse_id,
            'virtual_warehouse_name' => $this->relationLoaded('virtualWarehouse') ? $this->virtualWarehouse?->name : null,
            'statutory_max_days_limit' => $this->statutory_max_days_limit,
            'auto_invoice_on_expiry' => $this->auto_invoice_on_expiry,
            'min_stock_threshold' => $this->min_stock_threshold,
            'max_stock_threshold' => $this->max_stock_threshold,
            'status' => $this->status->value,
            'open_qty' => round((float) $open->sum('remaining_open_qty_at_partner'), 4),
            'open_value' => round((float) $open->sum(static fn ($lot): float => $lot->remaining_open_qty_at_partner * $lot->agreed_unit_price_at_delivery), 2),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
