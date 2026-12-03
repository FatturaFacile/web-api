<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Concerns;

/**
 * Tenant, pagination and the signed-in user for the mobile scanning controllers.
 */
trait InteractsWithScanning
{
    use InteractsWithWms;

    private function userId(): ?string
    {
        $id = request()->user()?->getAuthIdentifier();

        return $id !== null ? (string) $id : null;
    }
}
