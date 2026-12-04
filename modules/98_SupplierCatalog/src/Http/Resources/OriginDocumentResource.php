<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierCatalog\Application\Services\OriginDocumentService;
use Modules\SupplierCatalog\Models\SupplierOriginDocument;

/**
 * @mixin SupplierOriginDocument
 */
final class OriginDocumentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'supplier_id' => $this->supplier_id,
            'document_type' => $this->document_type->value,
            'number' => $this->number,
            'issue_date' => $this->issue_date->toDateString(),
            'valid_until' => $this->valid_until?->toDateString(),
            'issuing_authority' => $this->issuing_authority,
            'agreement_code' => $this->agreement_code,
            'status' => $this->status,
            'validity' => $this->validity(),
            'days_left' => $this->valid_until === null ? null : (int) now()->startOfDay()->diffInDays($this->valid_until->copy()->startOfDay(), false),
            'has_file' => $this->file_path !== null,
            'file_name' => $this->file_name,
            'notes' => $this->notes,
            'item_ids' => app(OriginDocumentService::class)->itemIds($this->resource),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
