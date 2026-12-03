<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Middleware;

use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\Request;
use Modules\PlatformScalability\Services\ScaleLimits;
use Modules\PlatformScalability\Support\ScalabilityException;
use Symfony\Component\HttpFoundation\Response;

/**
 * Payload and batch size guardrails of the plan of the tenant: a request body above max_payload_kb, or a JSON list of items, rows, lines, records or
 * entries longer than max_batch_rows, is refused with 413 before any work is done. File uploads are not measured here (the import endpoint has its own
 * upload ceiling and a row ceiling checked when the task is created).
 */
final class EnforcePayloadGuardrails
{
    private const array LIST_KEYS = ['items', 'rows', 'lines', 'records', 'entries'];

    public function __construct(private readonly TenantContext $tenants, private readonly ScaleLimits $limits) {}

    /**
     * @param  Closure(Request): Response  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        $tenantId = $this->tenants->getTenantId();

        if ($tenantId === null || $request->isMethodSafe() || str_starts_with((string) $request->header('Content-Type'), 'multipart/')) {
            return $next($request);
        }

        $limits = $this->limits->forTenant($tenantId);
        $kb = (int) ceil(((int) $request->header('Content-Length', '0')) / 1024);

        if ($kb > $limits['max_payload_kb']) {
            throw ScalabilityException::payloadTooLarge($limits['max_payload_kb']);
        }

        if ($request->isJson()) {
            foreach (self::LIST_KEYS as $key) {
                $list = $request->json($key);

                if (is_array($list) && count($list) > $limits['max_batch_rows']) {
                    throw ScalabilityException::batchTooLarge($limits['max_batch_rows']);
                }
            }
        }

        return $next($request);
    }
}
