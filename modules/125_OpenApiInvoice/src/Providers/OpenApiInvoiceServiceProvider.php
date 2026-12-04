<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\OpenApiInvoice\Console\SyncOpenApiInvoicesCommand;
use Modules\OpenApiInvoice\Models\OaiApiLog;
use Modules\OpenApiInvoice\Models\OaiCashier;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;
use Modules\OpenApiInvoice\Models\OaiEreport;
use Modules\OpenApiInvoice\Models\OaiInvoice;
use Modules\OpenApiInvoice\Models\OaiReceipt;
use Modules\OpenApiInvoice\Models\OaiSetting;
use Modules\OpenApiInvoice\Models\OaiStoreEvent;
use Modules\OpenApiInvoice\Models\OaiWebhookEvent;
use Modules\OpenApiInvoice\Policies\OpenApiInvoicePolicy;

/**
 * OpenAPI.com Invoice integration (invoice.openapi.com): SDI and EU / worldwide e-invoicing, Italian receipts and e-receipts with
 * stores and cashiers, French e-reporting, idempotent callbacks and the API call log.
 */
final class OpenApiInvoiceServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([OaiSetting::class, OaiCompanyConfiguration::class, OaiInvoice::class, OaiReceipt::class, OaiCashier::class, OaiStoreEvent::class, OaiEreport::class, OaiWebhookEvent::class, OaiApiLog::class] as $model) {
            Gate::policy($model, OpenApiInvoicePolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([SyncOpenApiInvoicesCommand::class]);
        }
    }
}
