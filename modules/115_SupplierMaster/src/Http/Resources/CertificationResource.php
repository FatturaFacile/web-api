<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Procurement\Models\SupplierDocument;
use Modules\SupplierMaster\Services\CertificationService;

/**
 * @property SupplierDocument $resource
 */
final class CertificationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $document = $this->resource;
        $state = app(CertificationService::class)->state($document);

        return [
            'id' => (string) $document->id,
            'supplier_id' => (string) $document->supplier_id,
            'document_type' => (string) $document->document_type,
            'certificate_number' => $document->certificate_number,
            'issuing_authority' => $document->issuing_authority,
            'country_code' => $document->country_code,
            'issued_at' => $document->issued_at?->toDateString(),
            'expires_at' => $document->expires_at?->toDateString(),
            'days_left' => $document->expires_at === null ? null : (int) now()->startOfDay()->diffInDays($document->expires_at->copy()->startOfDay(), false),
            'is_mandatory' => (bool) $document->is_mandatory,
            'is_blocking' => (bool) $document->is_blocking,
            'verification_status' => $document->verification_status,
            'verified_at' => $document->verified_at,
            'attachment_id' => $document->attachment_id,
            'notes' => $document->notes,
            'state' => $state->value,
        ];
    }
}
