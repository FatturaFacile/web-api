<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Models\Tenant;
use Modules\ArubaEInvoicing\Application\Services\ArubaDocumentService;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaDownload;

/**
 * Follows an asynchronous bulk download of Aruba until the archive is ready (Aruba asks to wait 10 seconds between the calls; at most 30 polls).
 */
final class PollArubaDownloadJob extends ArubaTenantJob
{
    private const int MaxPolls = 30;

    public function __construct(string $tenantId, public readonly string $downloadId, public readonly int $poll = 1)
    {
        parent::__construct($tenantId);
    }

    protected function run(Tenant $tenant, ArubaConfiguration $configuration): void
    {
        $download = ArubaDownload::query()->find($this->downloadId);

        if ($download === null || $download->status !== 'requested') {
            return;
        }

        $download = app(ArubaDocumentService::class)->pollDownload($configuration, $download);

        if ($download->status === 'ready') {
            return;
        }

        if ($this->poll >= self::MaxPolls) {
            $download->forceFill(['status' => 'failed', 'error' => __('aruba.errors.download_timeout')])->save();

            return;
        }

        self::dispatch($this->tenantId, $this->downloadId, $this->poll + 1)->delay(now()->addSeconds(10));
    }
}
