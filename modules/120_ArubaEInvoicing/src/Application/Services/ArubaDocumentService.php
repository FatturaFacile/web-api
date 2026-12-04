<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use Illuminate\Validation\ValidationException;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaDownload;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;
use Modules\SDI\Services\FatturaPaStylesheetRenderer;

/**
 * Files of the invoices exchanged through Aruba: the original XML / P7M, the ZIP with the notifications, the PDD (distribution package for the legal
 * preservation), a readable preview, and the asynchronous bulk archives. Every file is fetched once and kept with the ledger.
 */
final class ArubaDocumentService
{
    /** Archive types accepted by the download endpoints of Aruba. */
    public const array DownloadTypes = ['ReportExcel', 'DownloadPdf', 'DownloadAchiving', 'DownloadP7m', 'DownloadXml', 'DownloadNotifications'];

    public function __construct(
        private readonly ArubaClient $client,
        private readonly ArubaFileStore $files,
        private readonly ArubaTransmissionLedger $ledger,
        private readonly FatturaPaStylesheetRenderer $renderer,
    ) {}

    /**
     * @return array{content: string, filename: string}
     *
     * @throws ArubaApiException
     */
    public function xml(ArubaConfiguration $configuration, ArubaTransmission $transmission): array
    {
        $cached = $this->files->get($transmission->xml_path);

        if ($cached !== null) {
            return ['content' => $cached, 'filename' => $transmission->filename];
        }

        $detail = $this->client->invoiceDetail($configuration, $this->direction($transmission), ['filename' => $transmission->filename]);
        $content = base64_decode((string) ($detail['file'] ?? ''), true);

        if ($content === false || $content === '') {
            throw new ArubaApiException(__('aruba.errors.file_not_available'), ArubaApiException::NotFound, 404);
        }

        $transmission->forceFill(['xml_path' => $this->files->put((string) $transmission->tenant_id, $transmission->direction, $transmission->filename, $content)])->save();

        return ['content' => $content, 'filename' => $transmission->filename];
    }

    /**
     * Human readable rendering of the invoice with the official stylesheet.
     *
     * @throws ArubaApiException
     */
    public function preview(ArubaConfiguration $configuration, ArubaTransmission $transmission, string $style = 'ministerial'): string
    {
        return $this->renderer->render($this->xml($configuration, $transmission)['content'], $style);
    }

    /**
     * @return array{content: string, filename: string}
     *
     * @throws ArubaApiException
     */
    public function zip(ArubaConfiguration $configuration, ArubaTransmission $transmission): array
    {
        $name = $this->files->safeName($transmission->filename).'.zip';
        $cached = $this->files->get($transmission->zip_path);

        if ($cached !== null) {
            return ['content' => $cached, 'filename' => $name];
        }

        $content = $this->client->invoiceZip($configuration, $this->direction($transmission), ['filename' => $transmission->filename]);
        $transmission->forceFill(['zip_path' => $this->files->put((string) $transmission->tenant_id, $transmission->direction.'/zip', $name, $content)])->save();

        return ['content' => $content, 'filename' => $name];
    }

    /**
     * @return array{content: string, filename: string}
     *
     * @throws ArubaApiException with a 404 when the package is not available yet
     */
    public function pdd(ArubaConfiguration $configuration, ArubaTransmission $transmission): array
    {
        $name = $this->files->safeName($transmission->filename).'-pdd.zip';
        $cached = $this->files->get($transmission->pdd_path);

        if ($cached !== null) {
            return ['content' => $cached, 'filename' => $name];
        }

        $content = $this->client->invoicePdd($configuration, $this->direction($transmission), ['filename' => $transmission->filename]);
        $transmission->forceFill(['pdd_available' => true, 'pdd_path' => $this->files->put((string) $transmission->tenant_id, $transmission->direction.'/pdd', $name, $content)])->save();

        return ['content' => $content, 'filename' => $name];
    }

    /**
     * Ask Aruba for an archive of many invoices (at most 100 downloads and 50 MB per day for the account).
     *
     * @param  'out'|'in'  $direction
     * @param  list<string>  $transmissionIds  ids of the ledger rows
     * @param  list<string>  $types
     *
     * @throws ValidationException when a type or an invoice is not valid
     */
    public function requestDownload(ArubaConfiguration $configuration, string $direction, array $transmissionIds, array $types, ?string $userId): ArubaDownload
    {
        $unknown = array_diff($types, self::DownloadTypes);

        if ($types === [] || $unknown !== []) {
            throw ValidationException::withMessages(['types' => __('aruba.errors.invalid_download_type')]);
        }

        $arubaIds = ArubaTransmission::query()
            ->where('direction', $direction)
            ->whereIn('id', $transmissionIds)
            ->whereNotNull('aruba_id')
            ->pluck('aruba_id')
            ->map(static fn (mixed $id): string => (string) $id)
            ->all();

        if ($arubaIds === []) {
            throw ValidationException::withMessages(['ids' => __('aruba.errors.no_invoice_to_download')]);
        }

        $answer = $this->client->requestDownload($configuration, $direction, $arubaIds, $types);

        return ArubaDownload::query()->create([
            'direction' => $direction,
            'invoice_ids' => $arubaIds,
            'types' => $types,
            'job_id' => $answer['job_id'],
            'status' => 'requested',
            'requested_at' => now(),
            'created_by' => $userId,
        ]);
    }

    /**
     * Poll the job: when Aruba is ready the archive is fetched from its link and stored.
     *
     * @throws ArubaApiException
     */
    public function pollDownload(ArubaConfiguration $configuration, ArubaDownload $download): ArubaDownload
    {
        if ($download->status === 'ready' || $download->job_id === null) {
            return $download;
        }

        $state = $this->client->downloadJob($configuration, $download->job_id);

        if (! $state['ready'] || $state['url'] === null) {
            return $download;
        }

        $content = $this->client->fetchSignedUrl($state['url']);
        $download->forceFill([
            'status' => 'ready',
            'storage_path' => $this->files->put((string) $download->tenant_id, 'downloads', $download->job_id.'.zip', $content),
            'completed_at' => now(),
            'error' => null,
        ])->save();

        return $download;
    }

    /**
     * @return array{content: string, filename: string}|null null while the archive is not ready
     */
    public function archive(ArubaDownload $download): ?array
    {
        $content = $this->files->get($download->storage_path);

        return $content === null ? null : ['content' => $content, 'filename' => $this->files->safeName((string) $download->job_id).'.zip'];
    }

    /**
     * Refresh the status and the SDI errors of one invoice from Aruba.
     */
    public function refresh(ArubaConfiguration $configuration, ArubaTransmission $transmission): ArubaTransmission
    {
        $detail = $this->client->invoiceDetail($configuration, $this->direction($transmission), ['filename' => $transmission->filename], includeFile: false);

        return $this->ledger->upsertFromAruba($transmission->direction === ArubaTransmission::In ? 'in' : 'out', [...$detail, 'filename' => $transmission->filename]);
    }

    /**
     * @return 'out'|'in'
     */
    private function direction(ArubaTransmission $transmission): string
    {
        return $transmission->direction === ArubaTransmission::In ? 'in' : 'out';
    }
}
