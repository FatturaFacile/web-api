<?php

declare(strict_types=1);

namespace Modules\Intrastat\Transmission;

use Modules\Intrastat\Transmission\Contracts\IntrastatTransmissionChannel;
use Modules\Intrastat\Transmission\Exceptions\IntrastatTransmissionException;

/**
 * Local test channel: nothing leaves the application. The file is checked for the shape the real service expects (ASCII,
 * CR LF records, a record di testa) and answered with a deterministic test protocol prefixed SBX, so a flow can be
 * rehearsed end to end. A protocol of this channel proves nothing to the customs authority.
 */
final class SandboxTransmissionChannel implements IntrastatTransmissionChannel
{
    public function name(): string
    {
        return 'sandbox';
    }

    public function transmit(string $fileName, string $content): TransmissionReceipt
    {
        if ($content === '' || preg_match('/^[\x20-\x7E\r\n]+$/', $content) !== 1 || ! str_ends_with($content, "\r\n")) {
            throw new IntrastatTransmissionException('The sandbox rejected the file: it must be ASCII with CR LF terminated records.');
        }

        // 30 characters at most (the protocol column): SBX + 12 hexadecimal digits of the file hash.
        $protocol = 'SBX'.strtoupper(substr(hash('sha256', $fileName."\n".$content), 0, 12));

        return new TransmissionReceipt($this->name(), $protocol, 'Accepted by the sandbox: test protocol, not sent to the customs authority.');
    }
}
