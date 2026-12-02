<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Laravel\Sanctum\Sanctum;

/*
| Helpers shared by the self-billing feature tests (required once by each of them).
*/

if (! defined('SB_BASE')) {
    define('SB_BASE', '/api/v1/supplier-portal/self-billing');
}

if (! defined('SB_PORTAL')) {
    define('SB_PORTAL', '/api/v1/supplier-self-service/self-billing');
}

if (! function_exists('sbAs')) {
    /**
     * Acts as the user on the company: the returned test case sends the internal requests.
     */
    function sbAs(User $user, Tenant $tenant): mixed
    {
        Sanctum::actingAs($user);
        test()->flushHeaders();

        return test()->withHeader('X-Tenant-Id', $tenant->id);
    }
}

if (! function_exists('sbPortal')) {
    /**
     * Acts as the supplier owning the token: the returned test case sends the supplier portal requests.
     */
    function sbPortal(string $token): mixed
    {
        test()->flushHeaders();

        return test()->withHeader('X-Supplier-Token', $token);
    }
}

if (! function_exists('sbInTenant')) {
    /**
     * Reads records of the company outside of a request.
     */
    function sbInTenant(Tenant $tenant, callable $callback): mixed
    {
        return app(TenantContext::class)->runWithTenant($tenant, $callback);
    }
}
