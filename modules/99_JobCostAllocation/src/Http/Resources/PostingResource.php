<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\JobCostAllocation\Models\JobIndirectCostPosting;

/**
 * @mixin JobIndirectCostPosting
 */
final class PostingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'run_id' => $this->run_id,
            'pool_id' => $this->pool_id,
            'project_id' => $this->project_id,
            'posting_date' => $this->posting_date->toDateString(),
            'posting_type' => $this->posting_type->value,
            'driver_base' => $this->driver_base,
            'weight_percentage' => $this->weight_percentage,
            'amount' => $this->amount,
            'journal_reference' => $this->journal_reference,
            'reverses_posting_id' => $this->reverses_posting_id,
        ];
    }
}
