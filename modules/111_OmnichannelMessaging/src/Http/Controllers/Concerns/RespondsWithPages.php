<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Controllers\Concerns;

use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Pagination\LengthAwarePaginator;

/**
 * The {success, message, data, meta} envelope for a page of results.
 */
trait RespondsWithPages
{
    use ApiResponse;

    /**
     * @param  LengthAwarePaginator<int, *>  $page
     * @param  iterable<mixed>  $items  the already transformed rows of the page
     */
    protected function pageResponse(LengthAwarePaginator $page, iterable $items, string $message = 'OK'): JsonResponse
    {
        return $this->successResponse(is_array($items) ? $items : iterator_to_array($items, false), $message, 200, [
            'current_page' => $page->currentPage(),
            'last_page' => $page->lastPage(),
            'per_page' => $page->perPage(),
            'total' => $page->total(),
        ]);
    }

    protected function perPage(int $default = 25): int
    {
        return max(1, min(100, (int) request()->query('per_page', $default)));
    }
}
