<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use Illuminate\Support\Str;
use Modules\PublicAdministration\Application\Contracts\NsoGateway;
use Modules\PublicAdministration\Models\NsoOrder;

/**
 * Default NSO channel: the answer is kept on the order (response_xml) for the access point integration to pick up, and a local reference is returned.
 * No network access.
 */
final class RecordingNsoGateway implements NsoGateway
{
    public function send(NsoOrder $order, string $xml): string
    {
        return 'local-'.Str::uuid7()->toString();
    }
}
