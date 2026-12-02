<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Connectors;

use App\Exceptions\UnsafeOutboundUrlException;
use App\Services\Security\OutboundUrlGuard;
use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSession;
use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSessionFactory;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;

/**
 * Opens the IMAP session of an account. The mail server is a host the company typed in, so it goes through the outbound guard (server-side request
 * forgery defence): only hosts that resolve to public addresses are accepted and the connection goes to the address that was checked.
 */
final class SocketImapSessionFactory implements ImapSessionFactory
{
    public function __construct(private readonly OutboundUrlGuard $guard) {}

    public function open(CertifiedMailAccount $account): ImapSession
    {
        $host = trim((string) $account->imap_host);

        if ($host === '' || (string) $account->username === '') {
            throw CertifiedMailException::invalid('connection_not_configured');
        }

        $port = (int) ($account->imap_port ?: 993);

        try {
            $target = $this->guard->inspectHost($host, $port);
        } catch (UnsafeOutboundUrlException) {
            throw CertifiedMailException::invalid('connection_host_not_public');
        }

        return SocketImapSession::connect($target->addresses[0] ?? $target->host, $target->host, $port, $account->imap_encryption, (string) $account->username, (string) $account->password);
    }
}
