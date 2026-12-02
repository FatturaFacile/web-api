<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Connectors;

use Modules\CertifiedMailNlpGateway\Application\Dto\OutboundMessage;
use Modules\CertifiedMailNlpGateway\Application\Dto\SentMessage;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Modules\Communication\Exceptions\DeliveryFailedException;
use Modules\Communication\Services\SmtpTransportFactory;
use Symfony\Component\Mailer\Envelope;
use Symfony\Component\Mailer\Transport\Smtp\SmtpTransport;
use Symfony\Component\Mailer\Transport\TransportInterface;
use Symfony\Component\Mime\Address;
use Symfony\Component\Mime\Email;
use Throwable;

/**
 * Sends a message through the SMTP/S server of a certified mailbox (the PEC provider accepts, certifies and delivers it, or the Swiss mail gateway forwards
 * it to the platform). The SMTP connection is built by the shared factory, which only accepts public hosts and verifies the certificate.
 */
final class CertifiedSmtpSender
{
    public function __construct(private readonly SmtpTransportFactory $transports) {}

    /**
     * @throws CertifiedMailException
     */
    public function send(CertifiedMailAccount $account, OutboundMessage $message): SentMessage
    {
        $email = (new Email)
            ->from(new Address($message->from))
            ->to(...array_map(static fn (string $address): Address => new Address($address), $message->to))
            ->subject($message->subject)
            ->text($message->body);

        $email->getHeaders()->addIdHeader('Message-ID', $message->messageId);

        if ($message->inReplyTo !== null && $message->inReplyTo !== '') {
            $email->getHeaders()->addTextHeader('In-Reply-To', '<'.trim($message->inReplyTo, '<>').'>');
        }

        foreach ($message->attachments as $attachment) {
            $email->attach($attachment['content'], $attachment['name'], $attachment['mime']);
        }

        try {
            $transport = $this->transport($account);
            $transport->send($email, new Envelope(new Address($message->from), array_map(static fn (string $address): Address => new Address($address), $message->to)));

            return new SentMessage($message->messageId, $email->toString());
        } catch (DeliveryFailedException) {
            throw CertifiedMailException::invalid('connection_host_not_public');
        } catch (Throwable) {
            throw CertifiedMailException::invalid('send_failed');
        }
    }

    /**
     * Opens the SMTP connection and authenticates, without sending anything.
     *
     * @throws CertifiedMailException
     */
    public function test(CertifiedMailAccount $account): void
    {
        try {
            $transport = $this->transport($account);

            if ($transport instanceof SmtpTransport) {
                $transport->start();
                $transport->stop();
            }
        } catch (DeliveryFailedException) {
            throw CertifiedMailException::invalid('connection_host_not_public');
        } catch (Throwable) {
            throw CertifiedMailException::invalid('connection_smtp_failed');
        }
    }

    private function transport(CertifiedMailAccount $account): TransportInterface
    {
        return $this->transports->make([
            'host' => (string) $account->smtp_host,
            'port' => (string) ($account->smtp_port ?: 465),
            'encryption' => $account->smtp_encryption,
            'username' => (string) $account->username,
            'password' => (string) $account->password,
        ]);
    }
}
