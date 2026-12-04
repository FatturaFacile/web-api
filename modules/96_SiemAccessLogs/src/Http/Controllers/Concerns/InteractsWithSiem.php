<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Controllers\Concerns;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Carbon;
use Modules\SiemAccessLogs\Http\Middleware\EnforceActiveSession;
use Symfony\Component\HttpKernel\Exception\BadRequestHttpException;

/**
 * Tenant, user, paging and message lookup of the request for the SIEM controllers.
 */
trait InteractsWithSiem
{
    private function tenantId(): string
    {
        return app(TenantContext::class)->getTenantId() ?? throw new BadRequestHttpException(__('siem_access_logs.errors.tenant_required'));
    }

    private function actor(Request $request): User
    {
        $user = $request->user();

        return $user instanceof User ? $user : throw new BadRequestHttpException(__('siem_access_logs.errors.user_required'));
    }

    private function currentSessionId(Request $request): ?string
    {
        $id = $request->attributes->get(EnforceActiveSession::REQUEST_ATTRIBUTE);

        return is_string($id) ? $id : null;
    }

    private function message(string $key): string
    {
        return __('siem_access_logs.messages.'.$key);
    }

    private function date(mixed $value, bool $endOfDay = false): ?CarbonInterface
    {
        if (! is_string($value) || $value === '') {
            return null;
        }

        $moment = Carbon::parse($value, 'UTC');

        return $endOfDay && strlen($value) <= 10 ? $moment->endOfDay() : $moment;
    }

    /**
     * @param  LengthAwarePaginator<int, *>  $page
     * @param  iterable<mixed>  $items
     */
    private function paged(LengthAwarePaginator $page, iterable $items, string $messageKey = 'listed'): JsonResponse
    {
        return $this->successResponse($items, $this->message($messageKey), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }
}
