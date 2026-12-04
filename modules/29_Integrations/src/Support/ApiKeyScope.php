<?php

declare(strict_types=1);

namespace Modules\Integrations\Support;

/**
 * Scopes of an API key. Two spellings exist: "module.access" (reporting.read), checked by module.access on the module
 * routes, and "resource:access" (invoices:read), checked by the api.scope middleware on the public API. A resource scope
 * stands for an access on one module (config permissions.api_key_scope_modules), so a key can never be given more than
 * the person who creates it holds on that module.
 */
final class ApiKeyScope
{
    /**
     * @return array{module: string, access: string}|null null when the scope is malformed or names no known module
     */
    public static function resolve(string $scope): ?array
    {
        if (str_contains($scope, ':')) {
            [$resource, $access] = explode(':', $scope, 2);
            $module = config("permissions.api_key_scope_modules.{$resource}");
        } else {
            [$module, $access] = array_pad(explode('.', $scope, 2), 2, '');
        }

        if (! is_string($module) || ! in_array($access, ['read', 'write'], true) || config("permissions.modules.{$module}") === null) {
            return null;
        }

        return ['module' => $module, 'access' => $access];
    }
}
