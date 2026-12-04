<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Models\Tenant;
use Modules\ArubaEInvoicing\Application\Services\ArubaFileStore;
use Modules\ArubaEInvoicing\Application\Services\ArubaUploadService;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Uploads a FatturaPA file kept in the store (unsigned, to be signed by Aruba, or already signed as .p7m / XAdES).
 */
final class UploadArubaInvoiceJob extends ArubaTenantJob
{
    public function __construct(
        string $tenantId,
        public readonly string $storagePath,
        public readonly string $filename,
        public readonly bool $signed,
        public readonly ?string $userId = null,
        public readonly ?string $invoiceId = null,
    ) {
        parent::__construct($tenantId);
    }

    protected function run(Tenant $tenant, ArubaConfiguration $configuration): void
    {
        $content = app(ArubaFileStore::class)->get($this->storagePath);

        if ($content === null) {
            return;
        }

        $uploads = app(ArubaUploadService::class);
        $options = ['invoice_id' => $this->invoiceId, 'user_id' => $this->userId];

        if ($this->signed) {
            $uploads->uploadSigned($configuration, $this->filename, $content, $options);
        } else {
            $uploads->uploadUnsigned($configuration, $this->filename, $content, $options);
        }
    }
}
