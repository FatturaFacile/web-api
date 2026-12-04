<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\FiscalPrinters\Application\Services\PaymentTerminalService;
use Modules\FiscalPrinters\Domain\Services\ComplianceStrategyResolver;
use Modules\FiscalPrinters\Domain\Strategies\ItalianRegistratoreTelematicoStrategy;
use Modules\FiscalPrinters\Domain\Strategies\SwissPosReceiptStrategy;
use Modules\FiscalPrinters\Infrastructure\Protocols\AdeCloudDocumentoCommercialeBuilder;
use Modules\FiscalPrinters\Infrastructure\Protocols\CustomProtocolBuilder;
use Modules\FiscalPrinters\Infrastructure\Protocols\EpsonFiscalXmlBuilder;
use Modules\FiscalPrinters\Infrastructure\Protocols\RchProtocolBuilder;
use Modules\FiscalPrinters\Infrastructure\Protocols\SwissEscPosBuilder;
use Modules\FiscalPrinters\Infrastructure\Terminals\CloudPaymentTerminalAdapter;
use Modules\FiscalPrinters\Infrastructure\Terminals\Ep2PaymentTerminalAdapter;
use Modules\FiscalPrinters\Infrastructure\Terminals\TwintQrAdapter;
use Modules\FiscalPrinters\Infrastructure\Transport\ProtocolBuilderRegistry;
use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;
use Modules\FiscalPrinters\Models\PaymentTerminalTransaction;
use Modules\FiscalPrinters\Policies\FiscalPrintersPolicy;

/**
 * Fiscal printers and CH/IT receipt compliance (Mod 086): the country strategies, the protocol builders of the devices and the payment terminal adapters
 * are bound here, so that a new country, protocol or terminal is one more class in the list.
 */
final class FiscalPrintersServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(ComplianceStrategyResolver::class, static fn (): ComplianceStrategyResolver => new ComplianceStrategyResolver([
            new ItalianRegistratoreTelematicoStrategy,
            new SwissPosReceiptStrategy,
        ]));

        $this->app->singleton(ProtocolBuilderRegistry::class, static fn (): ProtocolBuilderRegistry => new ProtocolBuilderRegistry([
            new EpsonFiscalXmlBuilder,
            new CustomProtocolBuilder,
            new RchProtocolBuilder,
            new AdeCloudDocumentoCommercialeBuilder,
            new SwissEscPosBuilder,
        ]));

        $this->app->singleton(PaymentTerminalService::class, static fn ($app): PaymentTerminalService => new PaymentTerminalService([
            $app->make(Ep2PaymentTerminalAdapter::class),
            $app->make(CloudPaymentTerminalAdapter::class),
            $app->make(TwintQrAdapter::class),
        ]));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([FiscalPrinterDevice::class, FiscalReceiptEmission::class, DailyCorrispettiviClosure::class, PaymentTerminalTransaction::class] as $model) {
            Gate::policy($model, FiscalPrintersPolicy::class);
        }
    }
}
