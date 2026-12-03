<?php

declare(strict_types=1);

namespace Modules\Intrastat\Transmission\Contracts;

use Modules\Intrastat\Transmission\Exceptions\IntrastatTransmissionException;
use Modules\Intrastat\Transmission\TransmissionReceipt;

/**
 * A way to deliver the INTRA telematic file to the customs telematic service.
 */
interface IntrastatTransmissionChannel
{
    /**
     * Short code stored with every attempt (sandbox, adm_https, adm_sftp).
     */
    public function name(): string;

    /**
     * @throws IntrastatTransmissionException when the file could not be delivered or the channel is not configured
     */
    public function transmit(string $fileName, string $content): TransmissionReceipt;
}
