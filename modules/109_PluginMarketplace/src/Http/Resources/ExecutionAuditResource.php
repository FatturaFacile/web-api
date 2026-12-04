<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PluginMarketplace\Models\PluginExecutionAudit;

/**
 * @mixin PluginExecutionAudit
 */
final class ExecutionAuditResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'plugin_id' => $this->plugin_id,
            'hook_event_name' => $this->hook_event_name,
            'extension_point' => $this->extension_point,
            'duration_ms' => $this->duration_ms,
            'success' => $this->success,
            'error_log' => $this->error_log,
            'executed_at' => $this->executed_at->toIso8601String(),
        ];
    }
}
