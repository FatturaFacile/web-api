<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Contracts;

use Modules\CertifiedMailNlpGateway\Application\Dto\ConnectionTestResult;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchResult;
use Modules\CertifiedMailNlpGateway\Application\Dto\OutboundMessage;
use Modules\CertifiedMailNlpGateway\Application\Dto\SentMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;

/**
 * Protocol connector of a certified channel (PEC / REM over IMAP/S + SMTP/S, IncaMail and PrivaSphere over their API or mail gateway).
 */
interface CertifiedMailConnector
{
    /**
     * New messages of the account since its stored cursor, oldest first. The cursor is not advanced here: the caller does it once the messages are stored.
     */
    public function fetch(CertifiedMailAccount $account): FetchResult;

    public function send(CertifiedMailAccount $account, OutboundMessage $message): SentMessage;

    public function test(CertifiedMailAccount $account): ConnectionTestResult;
}
