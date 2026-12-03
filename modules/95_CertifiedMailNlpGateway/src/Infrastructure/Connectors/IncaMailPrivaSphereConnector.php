<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Connectors;

use App\Exceptions\UnsafeOutboundUrlException;
use App\Services\Security\OutboundUrlGuard;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Support\Facades\Http;
use Modules\CertifiedMailNlpGateway\Application\Contracts\CertifiedMailConnector;
use Modules\CertifiedMailNlpGateway\Application\Dto\ConnectionTestResult;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchedMessage;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchResult;
use Modules\CertifiedMailNlpGateway\Application\Dto\OutboundMessage;
use Modules\CertifiedMailNlpGateway\Application\Dto\SentMessage;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ReceiptType;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Throwable;

/**
 * Swiss recognized delivery platforms (IncaMail of Swiss Post, PrivaSphere; ZertES, OEl-LP, SchKG). Two modes per account:
 *
 * - API mode (`api_base_url` set): the platform gateway of the company exchanges JSON over HTTPS with bearer authentication:
 *   `GET {base}/messages?since={watermark}&limit=100` answers `{messages: [{id, raw_eml_base64, receipts: [{type, issued_at, token, reference}]}], watermark}`,
 *   `POST {base}/messages` takes `{message_id, from, to[], subject, body, attachments: [{name, mime, content_base64}]}` and answers `{reference}`,
 *   `GET {base}/ping` checks the credentials. Receipt `type` is dispatch_receipt, delivery_receipt, read_receipt or delivery_failure.
 * - Mail gateway mode (no `api_base_url`): the platform delivers messages and proofs to a mailbox read over IMAP/S, and replies leave through SMTP/S.
 *
 * Every request goes through the outbound guard (public hosts only, pinned addresses, no redirects).
 */
final class IncaMailPrivaSphereConnector implements CertifiedMailConnector
{
    private const int LIMIT = 100;

    public function __construct(private readonly OutboundUrlGuard $guard, private readonly PecImapConnector $mailGateway, private readonly CertifiedSmtpSender $smtp) {}

    public function fetch(CertifiedMailAccount $account): FetchResult
    {
        if (! $this->usesApi($account)) {
            return $this->mailGateway->fetch($account);
        }

        $response = $this->request($account)->get($this->url($account, '/messages'), ['since' => (string) $account->api_watermark, 'limit' => self::LIMIT]);

        if (! $response->successful()) {
            throw CertifiedMailException::invalid('connection_refused');
        }

        $messages = [];

        foreach ((array) $response->json('messages', []) as $item) {
            if (! is_array($item)) {
                continue;
            }

            $raw = base64_decode((string) ($item['raw_eml_base64'] ?? ''), true);
            $receipts = $this->receipts($item['receipts'] ?? []);

            // A platform item without a message carries only the proofs of a message we sent.
            if (($raw === false || $raw === '') && $receipts === []) {
                continue;
            }

            $messages[] = new FetchedMessage($raw === false ? '' : $raw, null, isset($item['id']) ? (string) $item['id'] : null, $receipts);
        }

        $watermark = $response->json('watermark');

        return new FetchResult($messages, 0, null, is_string($watermark) && $watermark !== '' ? $watermark : $account->api_watermark);
    }

    public function send(CertifiedMailAccount $account, OutboundMessage $message): SentMessage
    {
        if (! $this->usesApi($account)) {
            return $this->smtp->send($account, $message);
        }

        $payload = [
            'message_id' => $message->messageId, 'from' => $message->from, 'to' => $message->to, 'subject' => $message->subject, 'body' => $message->body,
            'attachments' => array_map(static fn (array $file): array => ['name' => $file['name'], 'mime' => $file['mime'], 'content_base64' => base64_encode($file['content'])], $message->attachments),
        ];

        $response = $this->request($account)->post($this->url($account, '/messages'), $payload);

        if (! $response->successful()) {
            throw CertifiedMailException::invalid('send_failed');
        }

        $raw = "Message-ID: <{$message->messageId}>\r\nFrom: {$message->from}\r\nTo: ".implode(', ', $message->to)."\r\nSubject: {$message->subject}\r\n\r\n{$message->body}";

        return new SentMessage($message->messageId, $raw, is_string($response->json('reference')) ? (string) $response->json('reference') : null);
    }

    public function test(CertifiedMailAccount $account): ConnectionTestResult
    {
        if (! $this->usesApi($account)) {
            return $this->mailGateway->test($account);
        }

        $response = $this->request($account)->get($this->url($account, '/ping'));

        if (! $response->successful()) {
            throw CertifiedMailException::invalid($response->status() === 401 || $response->status() === 403 ? 'connection_refused' : 'connection_unreachable');
        }

        return new ConnectionTestResult(true, 'connection_ok', ['mode' => 'api', 'platform' => $account->provider_type->value]);
    }

    private function usesApi(CertifiedMailAccount $account): bool
    {
        return trim((string) $account->api_base_url) !== '';
    }

    private function url(CertifiedMailAccount $account, string $path): string
    {
        return rtrim((string) $account->api_base_url, '/').$path;
    }

    private function request(CertifiedMailAccount $account): PendingRequest
    {
        try {
            $this->guard->inspectUrl((string) $account->api_base_url);
        } catch (UnsafeOutboundUrlException) {
            throw CertifiedMailException::invalid('connection_host_not_public');
        } catch (Throwable) {
            throw CertifiedMailException::invalid('connection_not_configured');
        }

        return $this->guard->protect(Http::acceptJson()->timeout(30)->withToken((string) $account->api_key), static fn (UnsafeOutboundUrlException $exception): CertifiedMailException => CertifiedMailException::invalid('connection_host_not_public'));
    }

    /**
     * @return list<array{type: string, issued_at: ?string, token: ?string, reference: ?string}>
     */
    private function receipts(mixed $items): array
    {
        $receipts = [];

        foreach (is_array($items) ? $items : [] as $item) {
            $type = is_array($item) ? ReceiptType::tryFrom((string) ($item['type'] ?? '')) : null;

            if ($type === null) {
                continue;
            }

            $receipts[] = [
                'type' => $type->value,
                'issued_at' => isset($item['issued_at']) ? (string) $item['issued_at'] : null,
                'token' => isset($item['token']) ? (string) $item['token'] : null,
                'reference' => isset($item['reference']) ? (string) $item['reference'] : null,
            ];
        }

        return $receipts;
    }
}
