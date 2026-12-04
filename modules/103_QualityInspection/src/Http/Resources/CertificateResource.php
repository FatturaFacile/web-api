<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\QualityInspection\Models\QiCertificate;

/**
 * A generated EN 10204 certificate; the PDF is downloaded from the certificate endpoint.
 *
 * @mixin QiCertificate
 */
final class CertificateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'number' => $this->number,
            'inspection_id' => $this->inspection_id,
            'certificate_type' => $this->certificate_type,
            'locale' => $this->locale,
            'file_size' => $this->file_size,
            'delivery_note_id' => $this->delivery_note_id,
            'generated_at' => $this->generated_at?->toIso8601String(),
        ];
    }
}
