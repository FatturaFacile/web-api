<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Sustainability\Models\EsgDisclosureReport;

/**
 * A generated disclosure report: download metadata and the SHA-256 for audit verification (the payload is not exposed).
 *
 * @mixin EsgDisclosureReport
 */
final class DisclosureReportResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'reporting_period_id' => $this->reporting_period_id,
            'standard' => $this->standard,
            'format' => $this->format,
            'locale' => $this->locale,
            'file_name' => $this->file_name,
            'size_bytes' => $this->size_bytes,
            'checksum_sha256' => $this->checksum_sha256,
            'generated_by' => $this->generated_by,
            'generated_at' => $this->generated_at->toIso8601String(),
            'download_url' => "/api/v1/sustainability/reports/{$this->id}/download",
        ];
    }
}
