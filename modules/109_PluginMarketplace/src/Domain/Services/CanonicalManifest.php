<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Services;

/**
 * The byte sequence a publisher signs: the manifest fields that define what the plugin may do (identity, version, scopes, hosts, entry points, schema), with
 * object keys sorted and unordered lists sorted, encoded as compact JSON. Changing one permission, one host or one handler changes the SHA-256.
 */
final class CanonicalManifest
{
    private const array SIGNED_FIELDS = [
        'plugin_id', 'name', 'description', 'version', 'author', 'license', 'min_core_version', 'max_core_version', 'category',
        'required_permissions', 'allowed_outbound_domains', 'entry_points', 'config_schema',
    ];

    /**
     * @param  array<string, mixed>  $manifest
     */
    public static function json(array $manifest): string
    {
        $subject = [];

        foreach (self::SIGNED_FIELDS as $field) {
            $subject[$field] = $manifest[$field] ?? null;
        }

        foreach (['required_permissions', 'allowed_outbound_domains'] as $set) {
            $values = array_map('strval', (array) $subject[$set]);
            sort($values);
            $subject[$set] = $values;
        }

        return (string) json_encode(self::sorted($subject), JSON_UNESCAPED_SLASHES | JSON_UNESCAPED_UNICODE | JSON_PRESERVE_ZERO_FRACTION);
    }

    /**
     * @param  array<string, mixed>  $manifest
     */
    public static function sha256(array $manifest): string
    {
        return hash('sha256', self::json($manifest));
    }

    private static function sorted(mixed $value): mixed
    {
        if (! is_array($value)) {
            return $value;
        }

        $value = array_map(self::sorted(...), $value);

        if (! array_is_list($value)) {
            ksort($value);
        }

        return $value;
    }
}
