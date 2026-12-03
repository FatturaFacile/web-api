<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * User, paging and message lookup of the request for the student information system controllers.
 */
trait InteractsWithUniversity
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function perPage(int $default = 25): int
    {
        return max(1, min(200, (int) request()->query('per_page', $default)));
    }

    private function message(string $key): string
    {
        return __('university_sis.messages.'.$key);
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
     * @param  class-string<JsonResource>  $resource
     */
    private function paged(LengthAwarePaginator $page, string $resource): JsonResponse
    {
        return $this->successResponse(
            $resource::collection($page->items()),
            $this->message('listed'),
            200,
            ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()],
        );
    }
}
