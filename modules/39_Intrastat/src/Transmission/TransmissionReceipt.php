<?php

declare(strict_types=1);

namespace Modules\Intrastat\Transmission;

/**
 * What a channel reports after delivering a file. A channel that only drops the file (SFTP) has no protocol yet: the
 * protocol of the receiving service is recorded later with the submit action of the list.
 */
final readonly class TransmissionReceipt
{
    public function __construct(
        public string $channel,
        public ?string $protocolNumber,
        public string $detail,
    ) {}
}
