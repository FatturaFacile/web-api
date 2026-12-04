<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Models\OaiEreport;

/**
 * @mixin OaiEreport
 */
final class EreportResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'kind' => $this->kind,
            'remote_id' => $this->remote_id,
            'fiscal_id' => $this->fiscal_id,
            'type_code' => $this->type_code,
            'document_id' => $this->document_id,
            'state' => $this->state,
            'payload' => $this->payload,
            'error_code' => $this->error_code,
            'error_message' => $this->error_message,
            'last_synced_at' => $this->last_synced_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
