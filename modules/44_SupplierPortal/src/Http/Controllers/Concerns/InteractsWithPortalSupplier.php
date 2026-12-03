<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers\Concerns;

use Illuminate\Http\Request;
use Modules\Procurement\Models\Supplier;

/**
 * The supplier (and, when the portal login identifies one, the portal user) that the portal middleware put on the request.
 * The tenant and the supplier always come from the authenticated portal principal, never from the request payload.
 */
trait InteractsWithPortalSupplier
{
    private function portalSupplier(Request $request): Supplier
    {
        $supplier = $request->attributes->get('portalSupplier');

        abort_unless($supplier instanceof Supplier, 401, 'The supplier could not be identified.');

        return $supplier;
    }

    private function portalUserId(Request $request): ?string
    {
        $user = $request->attributes->get('portalUser');

        if (is_object($user) && method_exists($user, 'getKey')) {
            return (string) $user->getKey();
        }

        return is_object($user) && isset($user->id) ? (string) $user->id : null;
    }

    private function perPage(Request $request): int
    {
        return max(1, min(100, (int) $request->query('per_page', 25)));
    }
}
