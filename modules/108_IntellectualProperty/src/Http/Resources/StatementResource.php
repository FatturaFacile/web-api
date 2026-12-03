<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IntellectualProperty\Http\Resources\Concerns\CastsAttributes;
use Modules\IntellectualProperty\Models\IpRoyaltyStatement;

/**
 * @mixin IpRoyaltyStatement
 */
final class StatementResource extends JsonResource
{
    use CastsAttributes;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $model = $this->resource;
        $data = $this->attributesOf($model, ['gross_sales_amount', 'deductions_amount', 'net_royalty_base_amount', 'units_sold', 'calculated_royalty_amount', 'advance_recouped_amount', 'net_royalty_after_recoupment', 'minimum_guarantee_target', 'minimum_guarantee_shortfall_amount', 'total_payable_or_receivable_gross', 'withholding_tax_rate', 'withholding_tax_amount', 'net_settlement_amount']);

        if ($model->relationLoaded('agreement') && $model->agreement !== null) {
            $data['agreement'] = ['id' => (string) $model->agreement->id, 'contract_code' => $model->agreement->contract_code, 'direction' => $model->agreement->direction->value];
        }

        return $data;
    }
}
