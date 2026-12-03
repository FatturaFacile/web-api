<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Controllers\Concerns;

use Illuminate\Http\Request;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Exceptions\SupplierQualificationException;
use Modules\SupplierPortal\Models\PortalSession;
use Modules\SupplierPortal\Models\SupplierPortalUser;

/**
 * The principal AuthenticateSupplierPortal puts on the request: the supplier (both ways in), and the portal user and
 * session (bearer session only).
 */
trait ResolvesPortalPrincipal
{
    private function portalSupplier(Request $request): Supplier
    {
        return $request->attributes->get('portalSupplier');
    }

    /**
     * @throws SupplierQualificationException when the request came in with the legacy supplier token
     */
    private function portalUser(Request $request): SupplierPortalUser
    {
        $user = $request->attributes->get('portalUser');

        return $user instanceof SupplierPortalUser ? $user : throw SupplierQualificationException::forbidden('portal_user_required');
    }

    private function portalSession(Request $request): ?PortalSession
    {
        $session = $request->attributes->get('portalSession');

        return $session instanceof PortalSession ? $session : null;
    }
}
