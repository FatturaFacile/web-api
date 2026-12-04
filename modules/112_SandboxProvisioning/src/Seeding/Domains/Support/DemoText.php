<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains\Support;

use Modules\SandboxProvisioning\Seeding\DemoSeedContext;

/**
 * Picks the text of the blueprint language. Italian is the reference language of both Swiss (Ticino) and Italian demo companies and the fallback of the
 * other languages, so a blueprint with another primary language never ends up with an empty text.
 */
final class DemoText
{
    public static function pick(DemoSeedContext $context, string $it, ?string $de = null, ?string $fr = null): string
    {
        return match ($context->language()) {
            'de' => $de ?? $it,
            'fr' => $fr ?? $it,
            default => $it,
        };
    }
}
