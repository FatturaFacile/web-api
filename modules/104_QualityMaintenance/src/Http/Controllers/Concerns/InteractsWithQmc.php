<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\QualityMaintenance\Services\QmcDictionary;

/**
 * User, paging and message helpers of the quality-maintenance controllers.
 */
trait InteractsWithQmc
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function perPage(int $default = 25): int
    {
        return max(1, min(100, (int) request()->query('per_page', $default)));
    }

    /** API message of the module in the language of the request (translation store, QMC.MSG.<key>). */
    private function message(string $key): string
    {
        return app(QmcDictionary::class)->message($key);
    }

    /**
     * @param  class-string<JsonResource>  $resource
     */
    private function paged(LengthAwarePaginator $page, string $resource): JsonResponse
    {
        return $this->successResponse($resource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }
}
