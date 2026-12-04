<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Scanning;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Scanning\Models\WmsScannerProfile;

/**
 * A scanner hardware profile: driver, intent / SDK settings, symbologies, feedback rules and wedge settings.
 *
 * @mixin WmsScannerProfile
 */
final class ScannerProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'vendor_driver' => $this->vendor_driver,
            'description' => $this->description,
            'config' => $this->config ?? (object) [],
            'symbologies' => $this->symbologies ?? [],
            'feedback_rules' => $this->feedback_rules ?? (object) [],
            'wedge' => $this->wedge ?? (object) [],
            'conflict_policy' => $this->conflict_policy,
            'is_default' => $this->is_default,
            'is_active' => $this->is_active,
            'devices_count' => $this->whenCounted('devices'),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
