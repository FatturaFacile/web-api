<?php

declare(strict_types=1);

namespace App\Contracts;

/**
 * Extra printable content of a delivery note supplied by a module (for example the ADR description of the dangerous goods). The delivery note template
 * includes the partial of the module when the provider returns data.
 */
interface DeliveryNoteAnnexProvider
{
    /**
     * @return array<string, mixed>|null the data the module partial needs, null when the delivery note has nothing to add
     */
    public function annexFor(string $deliveryNoteId, ?string $language): ?array;
}
