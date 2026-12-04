<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Fleet\Models\FleetImportBatch;

/**
 * A fuel card or Telepass file that was imported, with the counts of its rows.
 *
 * @mixin FleetImportBatch
 */
final class ImportBatchResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'provider' => $this->provider,
            'source_filename' => $this->source_filename,
            'total_rows' => $this->total_rows,
            'imported_rows' => $this->imported_rows,
            'duplicate_rows' => $this->duplicate_rows,
            'error_rows' => $this->error_rows,
            'errors' => $this->errors,
            'column_mapping' => $this->column_mapping,
            'status' => $this->status,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
