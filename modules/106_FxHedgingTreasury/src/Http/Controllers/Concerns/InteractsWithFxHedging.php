<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Controllers\Concerns;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * User, paging, dates and message lookup of the request for the FX hedging and treasury controllers.
 */
trait InteractsWithFxHedging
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

    private function message(string $key): string
    {
        return __('fx_hedging.messages.'.$key);
    }

    private function day(mixed $value): CarbonImmutable
    {
        return $value === null || $value === '' ? CarbonImmutable::today() : CarbonImmutable::parse((string) $value)->startOfDay();
    }

    /**
     * @param  class-string<JsonResource>  $resource
     * @param  LengthAwarePaginator<int, *>  $page
     */
    private function paged(LengthAwarePaginator $page, string $resource): JsonResponse
    {
        return $this->successResponse($resource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }
}
