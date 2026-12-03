<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use Illuminate\Support\Str;

/**
 * Recognises the address of an ERP record in a pasted link: a URL of the FatturaFacile web app (its own host only) whose path holds a record kind of the
 * configuration followed by the id of the record, such as /invoices/{uuid} or /procurement/purchase-orders/{uuid}.
 */
final class EntityLinkParser
{
    /**
     * @return array{segment: string, id: string}|null
     */
    public function parse(string $url): ?array
    {
        $parts = parse_url(trim($url));

        if (! is_array($parts) || ! isset($parts['host'], $parts['path']) || ! in_array($parts['scheme'] ?? '', ['http', 'https'], true)) {
            return null;
        }

        $appHost = parse_url((string) config('app.frontend_url'), PHP_URL_HOST);

        if (! is_string($appHost) || strcasecmp($parts['host'], $appHost) !== 0) {
            return null;
        }

        $segments = array_values(array_filter(explode('/', $parts['path']), static fn (string $segment): bool => $segment !== ''));
        $kinds = array_keys((array) config('collaboration_workspace.unfurl.entities', []));

        foreach ($segments as $index => $segment) {
            $next = $segments[$index + 1] ?? null;

            if (in_array($segment, $kinds, true) && $next !== null && Str::isUuid($next)) {
                return ['segment' => $segment, 'id' => strtolower($next)];
            }
        }

        return null;
    }
}
