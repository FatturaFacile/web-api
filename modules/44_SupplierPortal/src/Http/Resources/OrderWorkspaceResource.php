<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * The order workspace of the supplier (see OrderWorkspaceService): the order, its lines with open and announceable
 * quantities, the confirmation state and what the supplier can do next.
 *
 * @property array<string, mixed> $resource
 */
final class OrderWorkspaceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return (array) $this->resource;
    }
}
