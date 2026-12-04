<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ArubaEInvoicing\Models\ArubaEsitoCommittente;

/**
 * @mixin ArubaEsitoCommittente
 */
final class ArubaEsitoResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'transmission_id' => $this->aruba_transmission_id,
            'filename' => $this->filename,
            'sdi_id' => $this->sdi_id,
            'esito' => $this->esito,
            'description' => $this->descrizione,
            'esito_filename' => $this->esito_filename,
            'status' => $this->status,
            'error_code' => $this->error_code,
            'error_description' => $this->error_description,
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'last_checked_at' => $this->last_checked_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
