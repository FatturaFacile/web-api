<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Controllers\Concerns;

use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Pagination\LengthAwarePaginator;

/**
 * The {success, message, data, meta} envelope and the active company for the RMA controllers.
 */
trait InteractsWithRma
{
    use ApiResponse;

    protected function tenantId(): string
    {
        return (string) app(TenantContext::class)->getTenant()?->id;
    }

    /**
     * @param  LengthAwarePaginator<int, *>  $page
     * @param  array<int|string, mixed>  $items
     */
    protected function pageResponse(LengthAwarePaginator $page, array $items): JsonResponse
    {
        return $this->successResponse($items, 'OK', 200, [
            'current_page' => $page->currentPage(),
            'last_page' => $page->lastPage(),
            'per_page' => $page->perPage(),
            'total' => $page->total(),
        ]);
    }
}
