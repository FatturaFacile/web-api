<?php

declare(strict_types=1);

namespace Modules\SDI\Services;

use App\Exceptions\SdiProviderException;
use App\Models\Tenant;
use Symfony\Component\Mailer\Exception\TransportExceptionInterface;
use Throwable;

/**
 * Checks the certified mailbox of a tenant without sending any message to SDI: the SMTP server must accept the login and
 * the IMAP server must accept the login and open the INBOX.
 */
class PecConnectionTester
{
    public function __construct(
        private readonly PecMailer $mailer,
        private readonly PecMailboxFactory $mailboxes,
    ) {}

    /**
     * @return array{smtp: array{ok: bool, error: string|null}, imap: array{ok: bool, error: string|null}}
     */
    public function test(Tenant $tenant): array
    {
        return [
            'smtp' => $this->smtp($tenant),
            'imap' => $this->imap($tenant),
        ];
    }

    /**
     * @return array{ok: bool, error: string|null}
     */
    private function smtp(Tenant $tenant): array
    {
        if (empty($tenant->sdi_pec_smtp_host) || empty($tenant->sdi_pec_username)) {
            return ['ok' => false, 'error' => __('sdi.pec_not_configured')];
        }

        try {
            $this->mailer->probe($tenant);
        } catch (TransportExceptionInterface) {
            // The transport message may describe the network seen by the server, so it is not returned.
            return ['ok' => false, 'error' => __('sdi.pec_smtp_unreachable')];
        }

        return ['ok' => true, 'error' => null];
    }

    /**
     * @return array{ok: bool, error: string|null}
     */
    private function imap(Tenant $tenant): array
    {
        if (empty($tenant->sdi_pec_imap_host) || empty($tenant->sdi_pec_username)) {
            return ['ok' => false, 'error' => __('sdi.pec_not_configured')];
        }

        try {
            $this->mailboxes->open($tenant)->close();
        } catch (SdiProviderException) {
            return ['ok' => false, 'error' => __('sdi.pec_imap_unreachable')];
        } catch (Throwable $e) {
            report($e);

            return ['ok' => false, 'error' => __('sdi.pec_imap_unreachable')];
        }

        return ['ok' => true, 'error' => null];
    }
}
