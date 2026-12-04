<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * One key of the dictionary explorer with its five locales.
 *
 * @property array<string, mixed> $resource
 */
final class DictionaryEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return $this->resource;
    }
}
