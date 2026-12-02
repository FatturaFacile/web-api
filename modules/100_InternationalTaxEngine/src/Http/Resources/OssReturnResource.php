<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\InternationalTaxEngine\Models\OssReturn;
use Modules\InternationalTaxEngine\Models\OssReturnLine;

/**
 * @mixin OssReturn
 */
final class OssReturnResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'regime_type' => $this->regime_type->value,
            'quarter_period' => $this->quarter_period,
            'period_start_date' => $this->period_start_date->toDateString(),
            'period_end_date' => $this->period_end_date->toDateString(),
            'member_state_of_identification' => $this->member_state_of_identification,
            'status' => $this->status->value,
            'total_taxable_base_eur' => (string) $this->total_taxable_base_eur,
            'total_oss_vat_payable_eur' => (string) $this->total_oss_vat_payable_eur,
            'transaction_count' => $this->transaction_count,
            'exported_xml_file_id' => $this->exported_xml_file_id,
            'lipe_excluded' => true,
            'lines' => $this->whenLoaded('lines', fn (): array => $this->lines->map(static fn (OssReturnLine $line): array => [
                'id' => (string) $line->id,
                'country_iso2' => $line->country_iso2,
                'tax_category' => $line->tax_category,
                'vat_rate_applied' => (string) $line->vat_rate_applied,
                'taxable_base_eur' => (string) $line->taxable_base_eur,
                'vat_amount_eur' => (string) $line->vat_amount_eur,
                'invoice_count' => $line->invoice_count,
            ])->values()->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
