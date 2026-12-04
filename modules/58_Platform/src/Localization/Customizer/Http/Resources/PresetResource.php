<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * A vertical terminology preset with its state for the tenant.
 *
 * @property array<string, mixed> $resource
 */
final class PresetResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return $this->resource;
    }
}
