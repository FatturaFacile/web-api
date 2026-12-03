<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * The HCM dashboard figures, as computed by HcmDashboardService.
 *
 * @property array<string, mixed> $resource
 */
final class HcmDashboardResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return $this->resource;
    }

    /**
     * @return array<string, mixed>
     */
    public function with(Request $request): array
    {
        return ['success' => true, 'message' => __('hr_reconciliation.dashboard'), 'meta' => (object) []];
    }
}
