<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;

/**
 * User, paging and message lookup of the request for the MSP controllers.
 */
trait InteractsWithMsp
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
        return (string) __('msp_operations.messages.'.$key);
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
     * @return array<string, int>
     */
    private function pageMeta(LengthAwarePaginator $page): array
    {
        return ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()];
    }

    /**
     * @param  array<int, mixed>  $rows
     * @param  array<string, mixed>  $meta
     */
    private function listed(array $rows, array $meta = []): JsonResponse
    {
        return $this->successResponse($rows, $this->message('listed'), 200, $meta);
    }
}
