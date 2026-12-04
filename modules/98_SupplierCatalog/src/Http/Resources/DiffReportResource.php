<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierCatalog\Models\PriceDiffReport;

/**
 * @mixin PriceDiffReport
 */
final class DiffReportResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'import_id' => $this->import_id,
            'import_file_name' => $this->whenLoaded('import', fn (): ?string => $this->import?->file_name),
            'supplier_id' => $this->supplier_id,
            'supplier_name' => $this->whenLoaded('supplier', fn (): ?string => $this->supplier?->company_name),
            'threshold_percent' => $this->threshold_percent,
            'items_compared' => $this->items_compared,
            'items_changed' => $this->items_changed,
            'items_above_threshold' => $this->items_above_threshold,
            'items_new' => $this->items_new,
            'promoted_impacted' => $this->promoted_impacted,
            'status' => $this->status,
            'generated_at' => $this->generated_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
