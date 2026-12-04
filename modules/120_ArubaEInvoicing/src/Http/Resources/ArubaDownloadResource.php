<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ArubaEInvoicing\Models\ArubaDownload;

/**
 * @mixin ArubaDownload
 */
final class ArubaDownloadResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'direction' => $this->direction,
            'invoice_ids' => $this->invoice_ids,
            'types' => $this->types,
            'job_id' => $this->job_id,
            'status' => $this->status,
            'ready' => $this->status === 'ready',
            'error' => $this->error,
            'requested_at' => $this->requested_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
        ];
    }
}
