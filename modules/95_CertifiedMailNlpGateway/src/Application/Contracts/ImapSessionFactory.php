<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Contracts;

use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;

interface ImapSessionFactory
{
    /**
     * @throws CertifiedMailException when the server is not a public host, cannot be reached or refuses the login
     */
    public function open(CertifiedMailAccount $account): ImapSession;
}
