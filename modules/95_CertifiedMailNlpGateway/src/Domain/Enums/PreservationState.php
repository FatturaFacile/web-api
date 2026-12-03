<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

/**
 * State of the hand-over of the envelope to the digital preservation (Mod 025): `pending` waits for the next batch, `batched` is inside a draft or sealed
 * batch, `preserved` has been dispatched to the conservator.
 */
enum PreservationState: string
{
    case None = 'none';
    case Pending = 'pending';
    case Batched = 'batched';
    case Preserved = 'preserved';
}
