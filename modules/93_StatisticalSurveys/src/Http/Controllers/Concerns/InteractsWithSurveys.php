<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;

/**
 * User, paging and message lookup of the request for the statistical survey controllers.
 */
trait InteractsWithSurveys
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function perPage(int $default = 25): int
    {
        return max(1, min((int) config('statistical_surveys.drilldown_max_per_page', 100), (int) request()->query('per_page', $default)));
    }

    private function message(string $key): string
    {
        return __('statistical_surveys.messages.'.$key);
    }

    /**
     * @return array<string, mixed>
     */
    private function filters(): array
    {
        return request()->query();
    }

    /**
     * @param  LengthAwarePaginator<int, *>  $page
     * @return array{current_page: int, per_page: int, total: int, last_page: int}
     */
    private function pageMeta(LengthAwarePaginator $page): array
    {
        return ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()];
    }

    /**
     * @param  LengthAwarePaginator<int, *>  $page
     */
    private function paged(mixed $data, LengthAwarePaginator $page): JsonResponse
    {
        return $this->successResponse($data, $this->message('listed'), 200, $this->pageMeta($page));
    }
}
