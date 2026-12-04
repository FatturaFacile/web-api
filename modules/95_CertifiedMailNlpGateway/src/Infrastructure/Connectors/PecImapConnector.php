<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Connectors;

use Modules\CertifiedMailNlpGateway\Application\Contracts\CertifiedMailConnector;
use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSessionFactory;
use Modules\CertifiedMailNlpGateway\Application\Dto\ConnectionTestResult;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchedMessage;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchResult;
use Modules\CertifiedMailNlpGateway\Application\Dto\OutboundMessage;
use Modules\CertifiedMailNlpGateway\Application\Dto\SentMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;

/**
 * Italian PEC / European REM over IMAP/S (inbound, polled from the cursor UIDVALIDITY + last UID) and SMTP/S (outbound). Also serves the mail-gateway mode of
 * the Swiss platforms, which deliver their messages and proofs to a mailbox.
 */
final class PecImapConnector implements CertifiedMailConnector
{
    /**
     * Messages read per sync: a large backlog is drained over several runs.
     */
    public const int BATCH = 200;

    public function __construct(private readonly ImapSessionFactory $sessions, private readonly CertifiedSmtpSender $smtp) {}

    public function fetch(CertifiedMailAccount $account): FetchResult
    {
        $session = $this->sessions->open($account);

        try {
            $validity = $session->uidValidity();
            // A changed UIDVALIDITY invalidates every stored UID: the mailbox is read again from the start (messages already stored are skipped by their Message-ID).
            $cursor = $account->uid_validity !== null && $validity !== null && $account->uid_validity !== $validity ? 0 : (int) $account->last_uid;
            $messages = [];
            $last = $cursor;

            foreach (array_slice($session->uidsAfter($cursor), 0, self::BATCH) as $uid) {
                $messages[] = new FetchedMessage($session->fetch($uid), $uid);
                $last = $uid;
            }

            return new FetchResult($messages, $last, $validity);
        } finally {
            $session->close();
        }
    }

    public function send(CertifiedMailAccount $account, OutboundMessage $message): SentMessage
    {
        return $this->smtp->send($account, $message);
    }

    public function test(CertifiedMailAccount $account): ConnectionTestResult
    {
        $session = $this->sessions->open($account);

        try {
            $details = ['uid_validity' => $session->uidValidity(), 'smtp' => false];
        } finally {
            $session->close();
        }

        if ((string) $account->smtp_host !== '') {
            $this->smtp->test($account);
            $details['smtp'] = true;
        }

        return new ConnectionTestResult(true, 'connection_ok', $details);
    }
}
