<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\ValueObjects;

/**
 * Names derived from the reverse-DNS plugin id: the prefix of the plugin tables and the prefix of its localization keys.
 */
final class PluginIdentity
{
    /** Reverse-DNS id with at least three segments, for example ch.fatturafacile.postfinance-ebill. */
    public const string ID_PATTERN = '/^[a-z][a-z0-9]*(\.[a-z0-9][a-z0-9-]*){2,}$/';

    public static function isValidId(string $pluginId): bool
    {
        return strlen($pluginId) <= 120 && preg_match(self::ID_PATTERN, $pluginId) === 1;
    }

    /** `plg_<8 hex>_`: the only table namespace a plugin migration can touch (63 characters is the PostgreSQL limit). */
    public static function tablePrefix(string $pluginId): string
    {
        return 'plg_'.substr(hash('sha256', $pluginId), 0, 8).'_';
    }

    /** `PLG.<id with dots as underscores>.`: prefix of the localization keys the plugin registers for a company. */
    public static function translationPrefix(string $pluginId): string
    {
        return 'PLG.'.str_replace('.', '_', $pluginId).'.';
    }
}
