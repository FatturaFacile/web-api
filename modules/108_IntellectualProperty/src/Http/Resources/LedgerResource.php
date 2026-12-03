<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IntellectualProperty\Http\Resources\Concerns\CastsAttributes;
use Modules\IntellectualProperty\Models\IpPatentBoxLedger;

/**
 * @mixin IpPatentBoxLedger
 */
final class LedgerResource extends JsonResource
{
    use CastsAttributes;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $model = $this->resource;
        $data = $this->attributesOf($model, ['qualifying_rd_internal_costs', 'qualifying_rd_unrelated_outsourced_costs', 'non_qualifying_related_party_rd_costs', 'ip_acquisition_costs', 'oecd_nexus_ratio', 'eligible_ip_gross_income', 'eligible_ip_net_profit', 'ch_cantonal_relief_percentage', 'ch_tax_exempt_ip_income', 'ch_rd_super_deduction_extra_amount', 'it_super_deduction_110_amount', 'estimated_tax_saving_amount']);

        // The snapshot is large: the list carries the dossier flags only, the detail returns it.
        if (! $request->routeIs('ip.patent-box.ledgers.show')) {
            unset($data['dossier_snapshot'], $data['digital_timestamp_token']);
        }

        if ($model->relationLoaded('family') && $model->family !== null) {
            $data['family'] = ['id' => (string) $model->family->id, 'code' => $model->family->code, 'title' => $model->family->title];
        }

        return $data;
    }
}
