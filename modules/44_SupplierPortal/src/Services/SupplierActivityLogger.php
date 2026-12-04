<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Models\PortalAccessToken;
use Illuminate\Http\Request;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\SupplierActivityLog;

/**
 * The supplier activity log: every login, magic link redemption, download, quote, order confirmation or amendment, ASN,
 * document, invoice and bank or profile change of a supplier, and the decisions of the buyer on them, with the address
 * and the browser of the request and the values before and after. Secrets and free texts never go in the payloads:
 * ids, statuses, amounts and the changed field names do.
 */
final class SupplierActivityLogger
{
    /**
     * Activity of the supplier behind the request (identified by its personal token).
     *
     * @param  array<string, mixed>  $before
     * @param  array<string, mixed>  $after
     */
    public function supplier(Request $request, string $action, ?string $subjectType = null, ?string $subjectId = null, array $before = [], array $after = []): SupplierActivityLog
    {
        /** @var Supplier $supplier */
        $supplier = $request->attributes->get('portalSupplier');
        $access = $request->attributes->get('portalAccess');

        return $this->write($request, (string) $supplier->tenant_id, (string) $supplier->id, $access instanceof PortalAccessToken ? (string) $access->id : null, 'supplier', (string) $supplier->id, $action, $subjectType, $subjectId, $before, $after);
    }

    /**
     * Activity of the supplier when the token is known from a redemption (no authenticated request yet).
     *
     * @param  array<string, mixed>  $after
     */
    public function supplierSession(Request $request, Supplier $supplier, ?PortalAccessToken $access, string $action, ?string $subjectType = null, ?string $subjectId = null, array $after = []): SupplierActivityLog
    {
        return $this->write($request, (string) $supplier->tenant_id, (string) $supplier->id, $access?->id, 'supplier', (string) $supplier->id, $action, $subjectType, $subjectId, [], $after);
    }

    /**
     * Decision or action of a buyer on a record of a supplier.
     *
     * @param  array<string, mixed>  $before
     * @param  array<string, mixed>  $after
     */
    public function buyer(Request $request, string $tenantId, string $supplierId, ?string $userId, string $action, ?string $subjectType = null, ?string $subjectId = null, array $before = [], array $after = []): SupplierActivityLog
    {
        return $this->write($request, $tenantId, $supplierId, null, 'buyer', $userId, $action, $subjectType, $subjectId, $before, $after);
    }

    /**
     * @param  array<string, mixed>  $before
     * @param  array<string, mixed>  $after
     */
    private function write(Request $request, string $tenantId, ?string $supplierId, ?string $tokenId, string $actorType, ?string $actorId, string $action, ?string $subjectType, ?string $subjectId, array $before, array $after): SupplierActivityLog
    {
        return SupplierActivityLog::query()->create([
            'tenant_id' => $tenantId,
            'supplier_id' => $supplierId,
            'portal_access_token_id' => $tokenId,
            'actor_type' => $actorType,
            'actor_id' => $actorId,
            'action' => $action,
            'subject_type' => $subjectType,
            'subject_id' => $subjectId,
            'ip_address' => $request->ip(),
            'user_agent' => $request->userAgent() === null ? null : mb_substr($request->userAgent(), 0, 500),
            'payload_before' => $before === [] ? null : $before,
            'payload_after' => $after === [] ? null : $after,
            'diff' => $this->diff($before, $after),
            'created_at' => now(),
        ]);
    }

    /**
     * @param  array<string, mixed>  $before
     * @param  array<string, mixed>  $after
     * @return array<string, array{from: mixed, to: mixed}>|null
     */
    private function diff(array $before, array $after): ?array
    {
        $diff = [];

        foreach (array_unique([...array_keys($before), ...array_keys($after)]) as $key) {
            $from = $before[$key] ?? null;
            $to = $after[$key] ?? null;

            if ($from !== $to) {
                $diff[(string) $key] = ['from' => $from, 'to' => $to];
            }
        }

        return $diff === [] ? null : $diff;
    }
}
