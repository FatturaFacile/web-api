<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Scanning;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Scanning\Enums\ConflictPolicy;
use Modules\Wms\Scanning\Models\WmsScanSyncSetting;

/**
 * The offline synchronisation settings of the company: the conflict policy and the policies a scanner profile can choose from.
 *
 * @mixin WmsScanSyncSetting
 */
final class ScanSyncSettingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'conflict_policy' => $this->conflict_policy,
            'policies' => ConflictPolicy::values(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
