<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Models\OaiApiLog;

/**
 * @mixin OaiApiLog
 */
final class ApiLogResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'method' => $this->method,
            'path' => $this->path,
            'environment' => $this->environment,
            'status_code' => $this->status_code,
            'success' => $this->success,
            'attempts' => $this->attempts,
            'duration_ms' => $this->duration_ms,
            'request_summary' => $this->request_summary,
            'response_summary' => $this->response_summary,
            'error_message' => $this->error_message,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
