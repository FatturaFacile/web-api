<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Actions\Sdi\SendInvoiceToSdi;
use App\Models\Invoice;
use App\Models\Tenant;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Sends an invoice of the tenant to the SDI with the standard invoice engine; the channel of the tenant is Aruba, so the file travels through it.
 */
final class SendInvoiceViaArubaJob extends ArubaTenantJob
{
    public function __construct(string $tenantId, public readonly string $invoiceId)
    {
        parent::__construct($tenantId);
    }

    protected function run(Tenant $tenant, ArubaConfiguration $configuration): void
    {
        $invoice = Invoice::query()->find($this->invoiceId);

        if ($invoice !== null) {
            app(SendInvoiceToSdi::class)->execute($invoice);
        }
    }
}
