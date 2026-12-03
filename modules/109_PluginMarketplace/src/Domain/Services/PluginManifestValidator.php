<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Services;

use Modules\PluginMarketplace\Domain\Enums\PluginCategory;
use Modules\PluginMarketplace\Domain\Enums\PluginExtensionPoint;
use Modules\PluginMarketplace\Domain\Enums\PluginHook;
use Modules\PluginMarketplace\Domain\Enums\PluginPermission;
use Modules\PluginMarketplace\Domain\Enums\PluginUiSlot;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\ValueObjects\ManifestData;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;
use Modules\PluginMarketplace\Domain\ValueObjects\SemVer;

/**
 * Strict validator of a plugin.json: identity (reverse-DNS id, SemVer), license, core version range, RBAC scopes, the HTTPS outbound host allow-list (no
 * wildcard, no IP literal, no port or path), event hooks, UI slots and typed extension points (each needs its scope), the declarative migrations
 * (create_table / add_column on `plg_<hash>_*` tables only), the localization bundle and the configuration JSON schema.
 *
 * @phpstan-type Violation array{path: string, rule: string}
 */
final class PluginManifestValidator
{
    public const array LICENSES = ['MIT', 'Apache-2.0', 'BSD-2-Clause', 'BSD-3-Clause', 'MPL-2.0', 'LGPL-3.0-only', 'GPL-3.0-only', 'AGPL-3.0-only', 'Proprietary'];

    public const array LOCALES = ['it', 'en', 'de', 'fr', 'it-CH', 'it-IT', 'de-CH', 'fr-CH'];

    public const array COLUMN_TYPES = ['string', 'text', 'integer', 'bigInteger', 'boolean', 'decimal', 'date', 'dateTime', 'json', 'uuid'];

    private const string HOST_PATTERN = '/^(?=.{4,253}$)([a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?\.)+[a-z]{2,63}$/';

    private const string HANDLER_PATTERN = '/^[a-z][a-z0-9_.-]{0,79}$/';

    public function __construct(private readonly PluginConfigSchemaValidator $schemas) {}

    /**
     * @param  array<string, mixed>  $manifest
     *
     * @throws PluginDomainException manifest_invalid, with every violation in the context
     */
    public function validate(array $manifest): ManifestData
    {
        $errors = $this->errors($manifest);

        if ($errors !== []) {
            throw PluginDomainException::because('manifest_invalid', ['count' => count($errors), 'errors' => $errors]);
        }

        $permissions = array_map(static fn (mixed $value): PluginPermission => PluginPermission::from((string) $value), (array) $manifest['required_permissions']);

        return new ManifestData(
            pluginId: (string) $manifest['plugin_id'],
            name: trim((string) $manifest['name']),
            description: trim((string) $manifest['description']),
            version: (string) $manifest['version'],
            author: trim((string) $manifest['author']),
            license: (string) $manifest['license'],
            minCoreVersion: (string) $manifest['min_core_version'],
            maxCoreVersion: isset($manifest['max_core_version']) ? (string) $manifest['max_core_version'] : null,
            category: (string) $manifest['category'],
            requiredPermissions: array_values($permissions),
            allowedOutboundDomains: $this->normalizedDomains($manifest),
            entryPoints: (array) $manifest['entry_points'],
            configSchema: isset($manifest['config_schema']) && is_array($manifest['config_schema']) ? $manifest['config_schema'] : null,
        );
    }

    /**
     * @param  array<string, mixed>  $manifest
     * @return list<array{path: string, rule: string}>
     */
    public function errors(array $manifest): array
    {
        $errors = [...$this->identityErrors($manifest), ...$this->permissionErrors($manifest), ...$this->domainErrors($manifest)];

        $entryPoints = $manifest['entry_points'] ?? null;

        if (! is_array($entryPoints) || array_is_list($entryPoints)) {
            $errors[] = ['path' => 'entry_points', 'rule' => 'entry_points_required'];
        } else {
            $granted = $this->grantedScopes($manifest);
            $errors = [
                ...$errors,
                ...$this->hookErrors($entryPoints, $granted),
                ...$this->slotErrors($entryPoints, $granted),
                ...$this->extensionPointErrors($entryPoints, $granted),
                ...$this->migrationErrors($entryPoints, $manifest),
                ...$this->localizationErrors($entryPoints),
            ];

            if (($entryPoints['hooks'] ?? []) === [] && ($entryPoints['ui_slots'] ?? []) === [] && ($entryPoints['extension_points'] ?? []) === []) {
                $errors[] = ['path' => 'entry_points', 'rule' => 'entry_points_empty'];
            }
        }

        if (isset($manifest['config_schema'])) {
            $errors = is_array($manifest['config_schema'])
                ? [...$errors, ...$this->schemas->schemaErrors($manifest['config_schema'])]
                : [...$errors, ['path' => 'config_schema', 'rule' => 'schema_properties_required']];
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $manifest
     * @return list<array{path: string, rule: string}>
     */
    private function identityErrors(array $manifest): array
    {
        $errors = [];
        $pluginId = $manifest['plugin_id'] ?? null;

        if (! is_string($pluginId) || ! PluginIdentity::isValidId($pluginId)) {
            $errors[] = ['path' => 'plugin_id', 'rule' => 'plugin_id_format'];
        }

        foreach (['name' => 160, 'author' => 160, 'description' => 2000] as $field => $max) {
            $value = $manifest[$field] ?? null;

            if (! is_string($value) || trim($value) === '' || mb_strlen($value) > $max) {
                $errors[] = ['path' => $field, 'rule' => 'text_required'];
            }
        }

        $version = $manifest['version'] ?? null;
        $min = $manifest['min_core_version'] ?? null;
        $max = $manifest['max_core_version'] ?? null;

        if (! is_string($version) || ! SemVer::isValid($version)) {
            $errors[] = ['path' => 'version', 'rule' => 'semver'];
        }

        if (! is_string($min) || ! SemVer::isValid($min)) {
            $errors[] = ['path' => 'min_core_version', 'rule' => 'semver'];
        }

        if ($max !== null && (! is_string($max) || ! SemVer::isValid($max))) {
            $errors[] = ['path' => 'max_core_version', 'rule' => 'semver'];
        } elseif (is_string($max) && is_string($min) && SemVer::isValid($min) && SemVer::parse($max)->compare(SemVer::parse($min)) < 0) {
            $errors[] = ['path' => 'max_core_version', 'rule' => 'core_range_inverted'];
        }

        if (! in_array($manifest['license'] ?? null, self::LICENSES, true)) {
            $errors[] = ['path' => 'license', 'rule' => 'license_unknown'];
        }

        if (! in_array($manifest['category'] ?? null, PluginCategory::values(), true)) {
            $errors[] = ['path' => 'category', 'rule' => 'category_unknown'];
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $manifest
     * @return list<array{path: string, rule: string}>
     */
    private function permissionErrors(array $manifest): array
    {
        $permissions = $manifest['required_permissions'] ?? null;

        if (! is_array($permissions) || ! array_is_list($permissions)) {
            return [['path' => 'required_permissions', 'rule' => 'permissions_list']];
        }

        $errors = [];

        foreach ($permissions as $permission) {
            if (! is_string($permission) || ! in_array($permission, PluginPermission::values(), true)) {
                $errors[] = ['path' => 'required_permissions', 'rule' => 'permission_unknown'];
            }
        }

        if (count($permissions) !== count(array_unique(array_map('strval', $permissions)))) {
            $errors[] = ['path' => 'required_permissions', 'rule' => 'permission_duplicate'];
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $manifest
     * @return list<array{path: string, rule: string}>
     */
    private function domainErrors(array $manifest): array
    {
        $domains = $manifest['allowed_outbound_domains'] ?? [];

        if (! is_array($domains) || ! array_is_list($domains)) {
            return [['path' => 'allowed_outbound_domains', 'rule' => 'domains_list']];
        }

        $errors = [];

        foreach ($domains as $domain) {
            $rule = is_string($domain) ? $this->domainViolation($domain) : 'domain_invalid';

            if ($rule !== null) {
                $errors[] = ['path' => 'allowed_outbound_domains', 'rule' => $rule];
            }
        }

        $declaresScope = in_array(PluginPermission::OutboundHttpDomains->value, (array) ($manifest['required_permissions'] ?? []), true);

        if ($domains !== [] && ! $declaresScope) {
            $errors[] = ['path' => 'required_permissions', 'rule' => 'outbound_scope_required'];
        }

        if ($domains === [] && $declaresScope) {
            $errors[] = ['path' => 'allowed_outbound_domains', 'rule' => 'outbound_domains_required'];
        }

        return $errors;
    }

    private function domainViolation(string $domain): ?string
    {
        $host = strtolower(trim($domain));

        if (str_starts_with($host, 'http://')) {
            return 'domain_not_https';
        }

        $host = str_starts_with($host, 'https://') ? substr($host, 8) : $host;

        if (str_contains($host, '*')) {
            return 'domain_wildcard';
        }

        if (filter_var($host, FILTER_VALIDATE_IP) !== false) {
            return 'domain_ip_literal';
        }

        return preg_match(self::HOST_PATTERN, $host) === 1 ? null : 'domain_invalid';
    }

    /**
     * @param  array<string, mixed>  $manifest
     * @return list<string>
     */
    private function normalizedDomains(array $manifest): array
    {
        $hosts = [];

        foreach ((array) ($manifest['allowed_outbound_domains'] ?? []) as $domain) {
            $host = strtolower(trim((string) $domain));
            $hosts[] = str_starts_with($host, 'https://') ? substr($host, 8) : $host;
        }

        return array_values(array_unique($hosts));
    }

    /**
     * @param  array<string, mixed>  $manifest
     * @return list<string>
     */
    private function grantedScopes(array $manifest): array
    {
        return array_values(array_filter((array) ($manifest['required_permissions'] ?? []), 'is_string'));
    }

    /**
     * @param  array<string, mixed>  $entryPoints
     * @param  list<string>  $granted
     * @return list<array{path: string, rule: string}>
     */
    private function hookErrors(array $entryPoints, array $granted): array
    {
        $errors = [];

        foreach ($this->listOf($entryPoints, 'hooks', $errors) as $index => $hook) {
            $path = 'entry_points.hooks.'.$index;
            $event = is_array($hook) ? ($hook['event'] ?? null) : null;

            if (! is_string($event) || ! in_array($event, PluginHook::values(), true)) {
                $errors[] = ['path' => $path.'.event', 'rule' => 'hook_unknown'];
            } elseif (! in_array(PluginHook::from($event)->requiredPermission()->value, $granted, true)) {
                $errors[] = ['path' => $path.'.event', 'rule' => 'hook_permission_missing'];
            }

            if (! $this->isHandler(is_array($hook) ? ($hook['handler'] ?? null) : null)) {
                $errors[] = ['path' => $path.'.handler', 'rule' => 'handler_invalid'];
            }
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $entryPoints
     * @param  list<string>  $granted
     * @return list<array{path: string, rule: string}>
     */
    private function slotErrors(array $entryPoints, array $granted): array
    {
        $errors = [];

        foreach ($this->listOf($entryPoints, 'ui_slots', $errors) as $index => $slot) {
            $path = 'entry_points.ui_slots.'.$index;
            $name = is_array($slot) ? ($slot['slot'] ?? null) : null;

            if (! is_string($name) || ! in_array($name, PluginUiSlot::values(), true)) {
                $errors[] = ['path' => $path.'.slot', 'rule' => 'slot_unknown'];
            }

            if (! in_array(PluginPermission::RenderDashboardWidgets->value, $granted, true)) {
                $errors[] = ['path' => $path.'.slot', 'rule' => 'slot_permission_missing'];
            }

            if (! $this->isHandler(is_array($slot) ? ($slot['handler'] ?? null) : null)) {
                $errors[] = ['path' => $path.'.handler', 'rule' => 'handler_invalid'];
            }
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $entryPoints
     * @param  list<string>  $granted
     * @return list<array{path: string, rule: string}>
     */
    private function extensionPointErrors(array $entryPoints, array $granted): array
    {
        $errors = [];

        foreach ($this->listOf($entryPoints, 'extension_points', $errors) as $index => $point) {
            $path = 'entry_points.extension_points.'.$index;
            $name = is_array($point) ? ($point['point'] ?? null) : null;

            if (! is_string($name) || ! in_array($name, PluginExtensionPoint::values(), true)) {
                $errors[] = ['path' => $path.'.point', 'rule' => 'extension_point_unknown'];
            } else {
                $required = PluginExtensionPoint::from($name)->requiredPermission();

                if ($required !== null && ! in_array($required->value, $granted, true)) {
                    $errors[] = ['path' => $path.'.point', 'rule' => 'extension_permission_missing'];
                }
            }

            if (! $this->isHandler(is_array($point) ? ($point['handler'] ?? null) : null)) {
                $errors[] = ['path' => $path.'.handler', 'rule' => 'handler_invalid'];
            }
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $entryPoints
     * @param  array<string, mixed>  $manifest
     * @return list<array{path: string, rule: string}>
     */
    private function migrationErrors(array $entryPoints, array $manifest): array
    {
        $errors = [];
        $pluginId = is_string($manifest['plugin_id'] ?? null) ? $manifest['plugin_id'] : '';
        $prefix = PluginIdentity::tablePrefix($pluginId);
        $current = is_string($manifest['version'] ?? null) && SemVer::isValid($manifest['version']) ? SemVer::parse($manifest['version']) : null;
        $keys = [];

        foreach ($this->listOf($entryPoints, 'migrations', $errors) as $index => $migration) {
            $path = 'entry_points.migrations.'.$index;

            if (! is_array($migration)) {
                $errors[] = ['path' => $path, 'rule' => 'migration_invalid'];

                continue;
            }

            $key = $migration['key'] ?? null;

            if (! is_string($key) || preg_match('/^[a-z0-9_]{3,60}$/', $key) !== 1 || isset($keys[$key])) {
                $errors[] = ['path' => $path.'.key', 'rule' => 'migration_key'];
            } else {
                $keys[$key] = true;
            }

            $version = $migration['version'] ?? null;

            if (! is_string($version) || ! SemVer::isValid($version) || ($current !== null && SemVer::parse($version)->compare($current) > 0)) {
                $errors[] = ['path' => $path.'.version', 'rule' => 'migration_version'];
            }

            $operations = $migration['operations'] ?? null;

            if (! is_array($operations) || $operations === [] || ! array_is_list($operations)) {
                $errors[] = ['path' => $path.'.operations', 'rule' => 'migration_operations_required'];

                continue;
            }

            foreach ($operations as $position => $operation) {
                $errors = [...$errors, ...$this->operationErrors($path.'.operations.'.$position, $operation, $prefix)];
            }
        }

        return $errors;
    }

    /**
     * @return list<array{path: string, rule: string}>
     */
    private function operationErrors(string $path, mixed $operation, string $prefix): array
    {
        if (! is_array($operation)) {
            return [['path' => $path, 'rule' => 'migration_operation_invalid']];
        }

        $errors = [];
        $table = $operation['table'] ?? null;

        if (! is_string($table) || ! str_starts_with($table, $prefix) || preg_match('/^'.preg_quote($prefix, '/').'[a-z0-9_]{1,40}$/', $table) !== 1) {
            $errors[] = ['path' => $path.'.table', 'rule' => 'migration_table_namespace'];
        }

        $type = $operation['op'] ?? null;

        if ($type === 'create_table') {
            $columns = $operation['columns'] ?? null;

            if (! is_array($columns) || $columns === [] || ! array_is_list($columns)) {
                return [...$errors, ['path' => $path.'.columns', 'rule' => 'migration_columns_required']];
            }

            foreach ($columns as $column) {
                $errors = [...$errors, ...$this->columnErrors($path.'.columns', $column)];
            }

            return $errors;
        }

        if ($type === 'add_column') {
            return [...$errors, ...$this->columnErrors($path.'.column', $operation['column'] ?? null)];
        }

        return [...$errors, ['path' => $path.'.op', 'rule' => 'migration_operation_unsupported']];
    }

    /**
     * @return list<array{path: string, rule: string}>
     */
    private function columnErrors(string $path, mixed $column): array
    {
        if (! is_array($column)) {
            return [['path' => $path, 'rule' => 'migration_column_invalid']];
        }

        $name = $column['name'] ?? null;
        $errors = [];

        if (! is_string($name) || preg_match('/^[a-z][a-z0-9_]{0,40}$/', $name) !== 1 || in_array($name, ['id', 'tenant_id', 'created_at', 'updated_at'], true)) {
            $errors[] = ['path' => $path, 'rule' => 'migration_column_name'];
        }

        if (! in_array($column['type'] ?? null, self::COLUMN_TYPES, true)) {
            $errors[] = ['path' => $path, 'rule' => 'migration_column_type'];
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $entryPoints
     * @return list<array{path: string, rule: string}>
     */
    private function localizationErrors(array $entryPoints): array
    {
        $bundle = $entryPoints['localization'] ?? null;

        if ($bundle === null) {
            return [];
        }

        if (! is_array($bundle) || array_is_list($bundle)) {
            return [['path' => 'entry_points.localization', 'rule' => 'localization_invalid']];
        }

        $errors = [];

        foreach ($bundle as $locale => $texts) {
            $path = 'entry_points.localization.'.$locale;

            if (! in_array((string) $locale, self::LOCALES, true) || ! is_array($texts) || $texts === []) {
                $errors[] = ['path' => $path, 'rule' => 'localization_locale'];

                continue;
            }

            foreach ($texts as $key => $text) {
                if (preg_match('/^[a-z0-9_.]{1,80}$/', (string) $key) !== 1 || ! is_string($text) || trim($text) === '' || mb_strlen($text) > 500) {
                    $errors[] = ['path' => $path.'.'.$key, 'rule' => 'localization_entry'];
                }
            }
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $entryPoints
     * @param  list<array{path: string, rule: string}>  $errors
     * @return array<array-key, mixed>
     */
    private function listOf(array $entryPoints, string $key, array &$errors): array
    {
        $list = $entryPoints[$key] ?? [];

        if (! is_array($list) || ! array_is_list($list)) {
            $errors[] = ['path' => 'entry_points.'.$key, 'rule' => 'entry_list_invalid'];

            return [];
        }

        return $list;
    }

    private function isHandler(mixed $handler): bool
    {
        return is_string($handler) && preg_match(self::HANDLER_PATTERN, $handler) === 1;
    }
}
