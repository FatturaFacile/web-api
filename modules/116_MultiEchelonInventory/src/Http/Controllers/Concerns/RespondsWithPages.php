<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * Paginated list responses of the optimization workspace: the envelope with the page in `meta`.
 */
trait RespondsWithPages
{
    /**
     * @param  LengthAwarePaginator<int, *>  $page
     * @param  class-string<JsonResource>  $resource
     */
    protected function pageResponse(LengthAwarePaginator $page, string $resource): JsonResponse
    {
        return $this->successResponse(
            $resource::collection(collect($page->items())),
            __('inventory_optimization.messages.ok'),
            200,
            ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()],
        );
    }
}
