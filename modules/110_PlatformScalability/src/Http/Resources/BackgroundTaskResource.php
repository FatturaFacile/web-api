<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PlatformScalability\Models\BackgroundTask;

/**
 * @mixin BackgroundTask
 */
final class BackgroundTaskResource extends JsonResource
{
    /**
     * Storage paths are never exposed: artifacts and error reports are downloaded through the API.
     *
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->getKey(),
            'type' => $this->type,
            'queue' => $this->queue,
            'status' => $this->status->value,
            'is_final' => $this->status->isFinal(),
            'title' => $this->title,
            'progress' => $this->progress,
            'total_rows' => $this->total_rows,
            'processed_rows' => $this->processed_rows,
            'failed_rows' => $this->failed_rows,
            'attempts' => $this->attempts,
            'summary' => $this->result,
            'error_code' => $this->error_code,
            'error_message' => $this->error_message,
            'has_artifact' => $this->hasArtifact(),
            'artifact_name' => $this->artifact_name,
            'has_error_report' => $this->error_report_path !== null,
            'cancel_requested' => $this->cancel_requested_at !== null,
            'started_at' => $this->started_at?->toIso8601String(),
            'finished_at' => $this->finished_at?->toIso8601String(),
            'expires_at' => $this->expires_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
