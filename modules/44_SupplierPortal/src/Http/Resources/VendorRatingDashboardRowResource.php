<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\Supplier;

/**
 * One supplier of the vendor rating dashboard with its latest rating (the `rating_*` columns of the dashboard query);
 * a supplier never rated has a null tier and the flag `rated` false.
 *
 * @mixin Supplier
 */
final class VendorRatingDashboardRowResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $blocking = $this->getAttribute('rating_blocking_reasons');
        $tier = $this->getAttribute('rating_tier');

        return [
            'supplier_id' => $this->id,
            'supplier_code' => $this->supplier_code,
            'supplier_name' => $this->company_name,
            'supplier_status' => $this->status,
            'qualification_status' => $this->qualification_status,
            'rated' => $tier !== null,
            'snapshot_id' => $this->getAttribute('snapshot_id'),
            'tier' => $tier,
            'total_score' => $this->getAttribute('rating_score') === null ? null : number_format((float) $this->getAttribute('rating_score'), 2, '.', ''),
            'score_delta' => $this->getAttribute('rating_delta') === null ? null : number_format((float) $this->getAttribute('rating_delta'), 2, '.', ''),
            'previous_tier' => $this->getAttribute('rating_previous_tier'),
            'blocking_issues' => is_string($blocking) ? count((array) json_decode($blocking, true)) : (is_array($blocking) ? count($blocking) : 0),
            'computed_at' => $this->getAttribute('rating_computed_at') === null ? null : Carbon::parse((string) $this->getAttribute('rating_computed_at'))->toIso8601String(),
        ];
    }
}
