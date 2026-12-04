<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Infrastructure;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\RequestException;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Facades\Http;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaApiGroup;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Typed client of the Aruba Fatturazione Elettronica API v2. It owns the transport concerns only (tokens, limits, errors, retries); the meaning of the
 * answers is decided by the application services.
 *
 * HTTP errors are mapped to ArubaApiException: 400 bad request, 401 (the token is renewed once and the call repeated), 403, 404, 413 (file over 5 MB),
 * 429 (cool-down of the group) and 5xx (retried a few times before failing).
 */
final class ArubaClient
{
    public function __construct(
        private readonly ArubaTokenManager $tokens,
        private readonly ArubaRateLimiter $limiter,
    ) {}

    // ---------------------------------------------------------------- authentication and account (chapter 5)

    /**
     * @return array<string, mixed>
     */
    public function userInfo(ArubaConfiguration $configuration): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'GET', '/auth/userInfo', auth: true));
    }

    /**
     * @param  array<string, mixed>  $filters  countryCode, vatCode, status, size, page
     * @return array<string, mixed>
     */
    public function multicedenti(ArubaConfiguration $configuration, array $filters = []): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'GET', '/auth/multicedenti', query: $this->clean($filters), auth: true));
    }

    /**
     * @return array<string, mixed>
     */
    public function multicedenteById(ArubaConfiguration $configuration, string $id): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'GET', '/auth/multicedenti/'.rawurlencode($id), auth: true));
    }

    /**
     * Aruba prepares the report in the background: 202 means "ask again in 60 seconds", 200 carries the report.
     *
     * @return array{ready: bool, retry_after: int, report: list<array<string, mixed>>}
     */
    public function multicedentiReport(ArubaConfiguration $configuration): array
    {
        $response = $this->send($configuration, ArubaApiGroup::Other, 'POST', '/api/v2/multicedenti/report');

        if ($response->status() === 202) {
            return ['ready' => false, 'retry_after' => (int) ($response->header('Retry-After') ?: 60), 'report' => []];
        }

        return ['ready' => true, 'retry_after' => 0, 'report' => array_values((array) ($this->json($response)['report'] ?? []))];
    }

    // ---------------------------------------------------------------- financial communications (chapter 6)

    /**
     * @return array<string, mixed>
     */
    public function createComfin(ArubaConfiguration $configuration, string $userId, string $type, string $signedXml): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'POST', '/api/v2/comfin', json: [
            'userId' => $userId,
            'comunicationType' => $type,
            'dataFile' => base64_encode($signedXml),
        ]));
    }

    /**
     * @return array<string, mixed>
     */
    public function comfinStatus(ArubaConfiguration $configuration, string $requestId): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'GET', '/api/v2/comfin/'.rawurlencode($requestId)));
    }

    public function comfinPdd(ArubaConfiguration $configuration, string $requestId): string
    {
        return $this->send($configuration, ArubaApiGroup::Other, 'GET', '/api/v2/comfin/'.rawurlencode($requestId).'/pdd')->body();
    }

    // ---------------------------------------------------------------- uploads (chapter 7)

    /**
     * @param  array<string, mixed>  $options  senderPIVA, skipExtraSchema, dryRun, credential, domain
     * @return array{errorCode: string, errorDescription: string|null, uploadFileName: string|null}
     */
    public function upload(ArubaConfiguration $configuration, string $xml, array $options = []): array
    {
        return $this->uploadTo($configuration, '/services/invoice/upload', $xml, $options);
    }

    /**
     * @param  array<string, mixed>  $options  senderPIVA, skipExtraSchema, dryRun
     * @return array{errorCode: string, errorDescription: string|null, uploadFileName: string|null}
     */
    public function uploadSigned(ArubaConfiguration $configuration, string $signedContent, array $options = []): array
    {
        return $this->uploadTo($configuration, '/services/invoice/uploadSigned', $signedContent, $options);
    }

    // ---------------------------------------------------------------- invoices out / in (chapters 8, 9)

    /**
     * @param  'out'|'in'  $direction
     * @param  array<string, mixed>  $filters
     * @return array<string, mixed>
     */
    public function findInvoices(ArubaConfiguration $configuration, string $direction, array $filters): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Search, 'GET', $this->invoicesPath($direction), query: $this->clean($filters)));
    }

    /**
     * @param  'out'|'in'  $direction
     * @param  array{id?: string, filename?: string, idSdi?: string}  $key
     * @return array<string, mixed>
     */
    public function invoiceDetail(ArubaConfiguration $configuration, string $direction, array $key, bool $includeFile = true, bool $includePdf = false): array
    {
        $query = [...$key, 'includeFile' => $includeFile ? 'true' : 'false', 'includePdf' => $includePdf ? 'true' : 'false'];

        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'GET', $this->invoicesPath($direction).'/detail', query: $query));
    }

    /**
     * @param  'out'|'in'  $direction
     * @param  array{id?: string, filename?: string, idSdi?: string}  $key
     */
    public function invoiceZip(ArubaConfiguration $configuration, string $direction, array $key): string
    {
        return $this->send($configuration, ArubaApiGroup::Other, 'GET', $this->invoicesPath($direction).'/zip', query: $key)->body();
    }

    /**
     * Distribution package for the legal preservation. Aruba answers 404 when it is not available yet.
     *
     * @param  'out'|'in'  $direction
     * @param  array{id?: string, filename?: string, idSdi?: string}  $key
     */
    public function invoicePdd(ArubaConfiguration $configuration, string $direction, array $key): string
    {
        return $this->send($configuration, ArubaApiGroup::Other, 'GET', $this->invoicesPath($direction).'/pdd', query: $key)->body();
    }

    /**
     * Ask for an archive of many invoices. Aruba answers 202 with the location of the job.
     *
     * @param  'out'|'in'  $direction
     * @param  list<string>  $ids
     * @param  list<string>  $types  ReportExcel, DownloadPdf, DownloadAchiving, DownloadP7m, DownloadXml, DownloadNotifications
     * @return array{job_id: string|null, location: string|null, retry_after: int}
     */
    public function requestDownload(ArubaConfiguration $configuration, string $direction, array $ids, array $types): array
    {
        $response = $this->send($configuration, ArubaApiGroup::Other, 'POST', $this->invoicesPath($direction).'/download', json: ['ids' => $ids, 'types' => $types]);
        $location = $response->header('Location') ?: null;

        return [
            'job_id' => $location !== null ? basename(rtrim(parse_url($location, PHP_URL_PATH) ?: $location, '/')) : null,
            'location' => $location,
            'retry_after' => (int) ($response->header('Retry-After') ?: 10),
        ];
    }

    /**
     * Chapter 10: while the archive is being built Aruba answers with the status; when ready it redirects (302) to the file.
     *
     * @return array{ready: bool, url: string|null, retry_after: int}
     */
    public function downloadJob(ArubaConfiguration $configuration, string $jobId): array
    {
        $response = $this->send($configuration, ArubaApiGroup::Other, 'GET', '/api/v2/download/'.rawurlencode($jobId), followRedirects: false);

        if ($response->status() === 302 || $response->status() === 301) {
            return ['ready' => true, 'url' => $response->header('Location') ?: null, 'retry_after' => 0];
        }

        return ['ready' => false, 'url' => null, 'retry_after' => (int) ($response->header('Retry-After') ?: 10)];
    }

    /**
     * The archive is on a pre-signed link of Aruba: fetched without the Authorization header, it must not be sent to another host.
     */
    public function fetchSignedUrl(string $url): string
    {
        try {
            $response = Http::timeout((int) config('aruba_einvoicing.timeout_seconds', 30) * 4)->get($url);
        } catch (ConnectionException $e) {
            throw new ArubaApiException(__('aruba.errors.unreachable'), ArubaApiException::Network, previous: $e);
        }

        if ($response->failed()) {
            throw ArubaApiException::fromStatus($response->status(), $response->body());
        }

        return $response->body();
    }

    // ---------------------------------------------------------------- buyer outcome (chapter 11)

    /**
     * @param  array<string, mixed>  $payload  filename, sdiId, esito, numero, anno, posizione, descrizione, messageId
     * @return array<string, mixed>
     */
    public function sendEsitoCommittente(ArubaConfiguration $configuration, array $payload): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'POST', '/services/invoice/in/sendEsitoCommittente', json: $this->clean($payload)));
    }

    /**
     * @return array<string, mixed>
     */
    public function esitoCommittenteStatus(ArubaConfiguration $configuration, string $filename): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'GET', '/services/invoice/in/sendEsitoCommittente/'.rawurlencode($filename)));
    }

    // ---------------------------------------------------------------- notifications (chapters 12, 13)

    /**
     * @param  'out'|'in'  $direction
     * @param  array{id?: string, filename?: string}  $key
     * @return array<string, mixed>
     */
    public function notifications(ArubaConfiguration $configuration, string $direction, array $key): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Search, 'GET', $this->invoicesPath($direction).'/notifications', query: $key));
    }

    /**
     * @param  'out'|'in'  $direction
     * @return array<string, mixed>
     */
    public function notificationDetail(ArubaConfiguration $configuration, string $direction, string $filename): array
    {
        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'GET', $this->invoicesPath($direction).'/notifications/detail', query: ['filename' => $filename]));
    }

    // ---------------------------------------------------------------- SDI simulator (chapter 15, demo only)

    /**
     * @return array<string, mixed>
     */
    public function simulateInvoiceIn(ArubaConfiguration $configuration, string $country, string $vatCode, ?string $fiscalCode): array
    {
        $this->assertDemo($configuration);

        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'POST', '/services/sdisimulator/invoiceIn', json: $this->clean([
            'countryReceiver' => $country,
            'vatcodeReceiver' => $vatCode,
            'fiscalcodeReceiver' => $fiscalCode,
        ])));
    }

    /**
     * @return array<string, mixed>
     */
    public function simulateNotificationOut(ArubaConfiguration $configuration, string $invoiceFileName, string $notificationType): array
    {
        $this->assertDemo($configuration);

        return $this->json($this->send($configuration, ArubaApiGroup::Other, 'POST', '/services/sdisimulator/notificationOut', json: [
            'invoiceFileName' => $invoiceFileName,
            'notificationType' => $notificationType,
        ]));
    }

    // ---------------------------------------------------------------- transport

    /**
     * @param  array<string, mixed>  $options
     * @return array{errorCode: string, errorDescription: string|null, uploadFileName: string|null}
     */
    private function uploadTo(ArubaConfiguration $configuration, string $path, string $content, array $options): array
    {
        $maximum = (int) config('aruba_einvoicing.max_file_bytes');

        if (strlen($content) > $maximum) {
            throw new ArubaApiException(__('aruba.errors.file_too_large', ['mb' => (int) ($maximum / 1024 / 1024)]), ArubaApiException::TooLarge, 413);
        }

        $body = $this->json($this->send($configuration, ArubaApiGroup::Upload, 'POST', $path, json: [
            'dataFile' => base64_encode($content),
            'skipExtraSchema' => (bool) ($options['skipExtraSchema'] ?? false),
            'dryRun' => (bool) ($options['dryRun'] ?? false),
            ...$this->clean(array_intersect_key($options, array_flip(['senderPIVA', 'credential', 'domain']))),
        ]));

        return [
            'errorCode' => (string) ($body['errorCode'] ?? ''),
            'errorDescription' => isset($body['errorDescription']) ? (string) $body['errorDescription'] : null,
            'uploadFileName' => isset($body['uploadFileName']) ? (string) $body['uploadFileName'] : null,
        ];
    }

    /**
     * @param  array<string, mixed>  $query
     * @param  array<string, mixed>|null  $json
     *
     * @throws ArubaApiException
     */
    private function send(
        ArubaConfiguration $configuration,
        ArubaApiGroup $group,
        string $method,
        string $path,
        array $query = [],
        ?array $json = null,
        bool $auth = false,
        bool $followRedirects = true,
    ): Response {
        if (! $configuration->enabled) {
            throw ArubaApiException::configuration('integration_disabled');
        }

        $repeated = false;

        while (true) {
            $this->limiter->hit($configuration, $group);

            $response = $this->dispatch($configuration, $method, $path, $query, $json, $auth, $followRedirects, $this->tokens->accessToken($configuration));

            if ($response->status() === 401 && ! $repeated) {
                // The token was revoked or expired earlier than announced: sign in again once.
                $this->tokens->invalidate($configuration);
                $repeated = true;

                continue;
            }

            if ($response->status() === 429) {
                $retryAfter = (int) $response->header('Retry-After') ?: null;
                $this->limiter->cooldown($configuration, $group, $retryAfter);

                throw ArubaApiException::fromStatus(429, $response->body(), null, $retryAfter);
            }

            if ($response->failed()) {
                throw ArubaApiException::fromStatus($response->status(), $response->body(), $this->errorCode($response));
            }

            return $response;
        }
    }

    /**
     * @param  array<string, mixed>  $query
     * @param  array<string, mixed>|null  $json
     */
    private function dispatch(ArubaConfiguration $configuration, string $method, string $path, array $query, ?array $json, bool $auth, bool $followRedirects, string $token): Response
    {
        $environment = $configuration->environmentEnum();

        $request = Http::baseUrl($auth ? $environment->authUrl() : $environment->wsUrl())
            ->timeout((int) config('aruba_einvoicing.timeout_seconds', 30))
            ->withToken($token)
            ->acceptJson()
            ->retry(
                max(1, (int) config('aruba_einvoicing.http_retries', 2) + 1),
                500,
                static fn (\Throwable $e): bool => $e instanceof ConnectionException || ($e instanceof RequestException && $e->response->serverError()),
                throw: false,
            );

        if (! $followRedirects) {
            $request = $request->withoutRedirecting();
        }

        try {
            return $this->perform($request, $method, $path, $query, $json);
        } catch (ConnectionException $e) {
            throw new ArubaApiException(__('aruba.errors.unreachable'), ArubaApiException::Network, previous: $e);
        }
    }

    /**
     * @param  array<string, mixed>  $query
     * @param  array<string, mixed>|null  $json
     */
    private function perform(PendingRequest $request, string $method, string $path, array $query, ?array $json): Response
    {
        return match ($method) {
            'GET' => $request->get($path, $query),
            default => $request->withQueryParameters($query)->post($path, $json ?? []),
        };
    }

    /**
     * @return array<string, mixed>
     */
    private function json(Response $response): array
    {
        $decoded = $response->json();

        return is_array($decoded) ? $decoded : [];
    }

    private function errorCode(Response $response): ?string
    {
        $code = $response->json('errorCode') ?? $response->json('error');

        return $code === null ? null : (string) $code;
    }

    /**
     * @param  array<string, mixed>  $values
     * @return array<string, mixed>
     */
    private function clean(array $values): array
    {
        return array_filter($values, static fn (mixed $value): bool => $value !== null && $value !== '');
    }

    /**
     * @param  'out'|'in'  $direction
     */
    private function invoicesPath(string $direction): string
    {
        return $direction === 'out' ? '/api/v2/invoices-out' : '/api/v2/invoices-in';
    }

    private function assertDemo(ArubaConfiguration $configuration): void
    {
        if (! $configuration->environmentEnum()->hasSimulator()) {
            throw ArubaApiException::configuration('simulator_demo_only');
        }
    }
}
