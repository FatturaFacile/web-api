<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MasterDataManagement\Domain\ValueObjects\BusinessRegistryLookupResult;

/**
 * One certified company of an official registry.
 *
 * @property BusinessRegistryLookupResult $resource
 */
final class RegistryLookupResultResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return $this->resource->toArray();
    }
}
