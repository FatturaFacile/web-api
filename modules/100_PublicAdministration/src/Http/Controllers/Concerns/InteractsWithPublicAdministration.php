<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Controllers\Concerns;

use Closure;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;
use Illuminate\Validation\ValidationException;
use Modules\PublicAdministration\Application\Services\PaDictionary;
use Modules\PublicAdministration\Domain\Exceptions\NsoOrderException;

/**
 * User, paging and message lookup of the request for the public administration controllers. The messages are the texts of the translation seeders.
 */
trait InteractsWithPublicAdministration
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
        return app(PaDictionary::class)->message($key);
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

    /**
     * Runs an NSO operation and turns a broken rule into a 422 whose message is the localized text of its code.
     *
     * @template T
     *
     * @param  Closure(): T  $operation
     * @return T
     *
     * @throws ValidationException
     */
    private function guarded(Closure $operation): mixed
    {
        try {
            return $operation();
        } catch (NsoOrderException $e) {
            throw ValidationException::withMessages(['nso' => [app(PaDictionary::class)->nsoError($e->errorCode, $e->params)]]);
        }
    }
}
