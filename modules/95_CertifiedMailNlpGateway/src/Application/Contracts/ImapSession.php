<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Contracts;

/**
 * An open IMAP session on the INBOX of a certified mailbox.
 */
interface ImapSession
{
    public function uidValidity(): ?int;

    /**
     * UIDs of the INBOX messages newer than the given one, oldest first.
     *
     * @return list<int>
     */
    public function uidsAfter(int $uid): array;

    /**
     * Raw RFC 822 source of a message. The message is not marked as read.
     */
    public function fetch(int $uid): string;

    public function close(): void;
}
