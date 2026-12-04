<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Http\Controllers\Concerns;

use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SandboxProvisioning\Application\Services\DemoTextRepository;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;

/**
 * Turns the refusals of the sandbox domain into RFC 7807 problem details and reads the locale of the request.
 */
trait RespondsToSandboxErrors
{
    use ApiResponse;

    /**
     * @param  callable(): JsonResponse  $action
     */
    private function guarded(callable $action): JsonResponse
    {
        try {
            return $action();
        } catch (SandboxException $exception) {
            return $this->problemDetailsResponse(
                title: __('sandbox_provisioning.errors.title'),
                detail: $exception->getMessage(),
                status: $exception->status,
                type: 'https://fatturafacile.dev/problems/sandbox/'.$exception->reason,
            );
        }
    }

    private function localeOf(Request $request): string
    {
        return DemoTextRepository::normalize((string) ($request->query('locale') ?: $request->input('locale') ?: $request->header('Accept-Language')));
    }
}
