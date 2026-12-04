<?php

declare(strict_types=1);

namespace Modules\ItalianVat\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\ServiceProvider;
use Modules\GeneralLedger\Events\PassiveInvoicePostedEvent;
use Modules\Invoicing\Events\InvoicePostedEvent;
use Modules\ItalianVat\Contracts\LipeSignatureVerifier;
use Modules\ItalianVat\Events\PlafondExceeded;
use Modules\ItalianVat\Listeners\NotifyPlafondExceededListener;
use Modules\ItalianVat\Listeners\RecordDocumentInVatRegistersListener;
use Modules\ItalianVat\Services\OpenSslLipeSignatureVerifier;

/**
 * Italian VAT compliance (Mod 029): VAT registers with sectionals and definitive print, plafond of the habitual exporters,
 * quarterly LIPE, annual VAT reconciliation and Certificazione Unica. Loads the routes and the PDF views.
 */
final class ItalianVatServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->bind(LipeSignatureVerifier::class, OpenSslLipeSignatureVerifier::class);
    }

    public function boot(): void
    {
        Event::listen(PlafondExceeded::class, NotifyPlafondExceededListener::class);
        Event::listen(InvoicePostedEvent::class, [RecordDocumentInVatRegistersListener::class, 'handleSales']);
        Event::listen(PassiveInvoicePostedEvent::class, [RecordDocumentInVatRegistersListener::class, 'handlePurchase']);
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'italian-vat');
    }
}
