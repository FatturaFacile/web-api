<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers\Concerns;

use App\Http\Responses\ApiResponse;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Services\ArubaConfigurationService;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Symfony\Component\HttpFoundation\Response as HttpResponse;

/**
 * Shared helpers of the Aruba controllers: the configuration of the tenant, paging, downloads and the mapping of the Aruba errors to RFC 7807 answers.
 */
trait InteractsWithAruba
{
    use ApiResponse;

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
        return __('aruba.messages.'.$key);
    }

    /**
     * @throws ArubaApiException when the tenant has no Aruba configuration
     */
    private function configuration(): ArubaConfiguration
    {
        return app(ArubaConfigurationService::class)->require();
    }

    /**
     * @param  class-string<JsonResource>  $resource
     * @param  LengthAwarePaginator<int, *>  $page
     */
    private function paged(LengthAwarePaginator $page, string $resource): JsonResponse
    {
        return $this->successResponse($resource::collection($page->items()), $this->message('listed'), HttpResponse::HTTP_OK, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }

    /**
     * @param  array{content: string, filename: string}  $file
     */
    private function download(array $file, string $contentType): Response
    {
        return response($file['content'], HttpResponse::HTTP_OK, [
            'Content-Type' => $contentType,
            'Content-Disposition' => 'attachment; filename="'.str_replace(['"', "\r", "\n"], '', $file['filename']).'"',
            'Content-Length' => (string) strlen($file['content']),
        ]);
    }

    private function arubaProblem(ArubaApiException $e): JsonResponse
    {
        $status = match ($e->category) {
            ArubaApiException::Validation, ArubaApiException::BadRequest, ArubaApiException::Configuration => HttpResponse::HTTP_UNPROCESSABLE_ENTITY,
            ArubaApiException::TooLarge => HttpResponse::HTTP_REQUEST_ENTITY_TOO_LARGE,
            ArubaApiException::RateLimited => HttpResponse::HTTP_TOO_MANY_REQUESTS,
            ArubaApiException::NotFound => HttpResponse::HTTP_NOT_FOUND,
            default => HttpResponse::HTTP_BAD_GATEWAY,
        };

        $response = $this->problemDetailsResponse(
            title: __('aruba.errors.title.'.$e->category),
            detail: $e->getMessage(),
            status: $status,
            type: 'aruba:'.$e->category,
            invalidParams: $e->arubaCode !== null ? ['aruba_code' => $e->arubaCode] : [],
        );

        if ($e->retryAfterSeconds !== null) {
            $response->headers->set('Retry-After', (string) $e->retryAfterSeconds);
        }

        return $response;
    }

    /**
     * Run an action and turn the errors of Aruba into problem details answers.
     *
     * @param  callable(): (JsonResponse|Response)  $action
     */
    private function guard(callable $action): JsonResponse|Response
    {
        try {
            return $action();
        } catch (ArubaApiException $e) {
            return $this->arubaProblem($e);
        }
    }
}
