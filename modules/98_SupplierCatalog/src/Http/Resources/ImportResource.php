<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierCatalog\Models\CatalogImport;

/**
 * @mixin CatalogImport
 */
final class ImportResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'supplier_id' => $this->supplier_id,
            'supplier_name' => $this->whenLoaded('supplier', fn (): ?string => $this->supplier?->company_name),
            'format' => $this->format->value,
            'detected_format' => $this->detected_format?->value,
            'status' => $this->status->value,
            'file_name' => $this->file_name,
            'file_size' => $this->file_size,
            'charset' => $this->charset,
            'currency' => $this->currency,
            'diff_threshold' => $this->diff_threshold,
            'total_rows' => $this->total_rows,
            'processed_rows' => $this->processed_rows,
            'progress_percent' => $this->progressPercent(),
            'inserted_rows' => $this->inserted_rows,
            'updated_rows' => $this->updated_rows,
            'skipped_rows' => $this->skipped_rows,
            'error_rows' => $this->error_rows,
            'error_log' => $this->error_log ?? [],
            'error_summary' => $this->error_summary,
            'diff_report_id' => $this->diff_report_id,
            'started_at' => $this->started_at?->toIso8601String(),
            'finished_at' => $this->finished_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
