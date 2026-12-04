<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Services;

/**
 * The module a text belongs to: the scope stored with it, otherwise the first segment of its key (`invoicing.fields.x`,
 * `GL.VAT_METHOD`) in lower case.
 */
final class ModuleScopeResolver
{
    public static function forKey(string $key, ?string $stored = null): string
    {
        if ($stored !== null && $stored !== '') {
            return $stored;
        }

        return strtolower(explode('.', $key, 2)[0]);
    }
}
