<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Middleware;

use App\Http\Responses\ApiResponse;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\Request;
use Modules\ElectronicsRepair\Models\QuoteUpdate;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Symfony\Component\HttpFoundation\Response;

/**
 * Public tracking and quote approval routes: the unguessable token of the route is the only thing that selects the company, either the
 * tracking token of a ticket (`ticket`) or the approval token of a microscope quote (`quote`). A company id sent by the client is never read.
 * An unknown token answers a plain 404, never a hint on which half of the data exists.
 */
final class ResolvePublicRepair
{
    use ApiResponse;

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next, string $kind = 'ticket'): Response
    {
        $token = (string) $request->route('token');
        $tenantId = $this->tenantIdOf($kind, $token);
        $tenant = $tenantId === null ? null : Tenant::query()->whereKey($tenantId)->where('status', 'active')->first();

        if ($tenant === null) {
            return $this->problemDetailsResponse(title: 'Not Found', detail: 'This repair page does not exist.', status: Response::HTTP_NOT_FOUND);
        }

        if ($tenant->is_maintenance) {
            return $this->problemDetailsResponse(title: __('backup.maintenance.title'), detail: __('backup.maintenance.detail'), status: Response::HTTP_SERVICE_UNAVAILABLE);
        }

        $previous = $this->tenantContext->isExplicit() ? $this->tenantContext->getTenant() : null;
        $this->tenantContext->setTenant($tenant);

        try {
            return $next($request);
        } finally {
            $previous === null ? $this->tenantContext->clear() : $this->tenantContext->setTenant($previous);
        }
    }

    private function tenantIdOf(string $kind, string $token): ?string
    {
        if ($token === '' || strlen($token) > 64) {
            return null;
        }

        $tenantId = $kind === 'quote'
            ? QuoteUpdate::withoutGlobalScopes()->whereNull('deleted_at')->where('approval_token', $token)->value('tenant_id')
            : RepairTicket::withoutGlobalScopes()->whereNull('deleted_at')->where('tracking_token', $token)->value('tenant_id');

        return $tenantId === null ? null : (string) $tenantId;
    }
}
