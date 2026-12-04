<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Providers;

use App\Contracts\AdrLoadAssessor;
use App\Contracts\DeliveryNoteAnnexProvider;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\DangerousGoods\Application\Services\AdrDictionary;
use Modules\DangerousGoods\Application\Services\AdrLoadAssessmentAdapter;
use Modules\DangerousGoods\Application\Services\DeliveryNoteAdrAnnex;
use Modules\DangerousGoods\Domain\Services\Adr1000PointsCalculator;
use Modules\DangerousGoods\Domain\Services\TunnelCodeResolver;
use Modules\DangerousGoods\Listeners\GuardDeliveryNoteDispatchListener;
use Modules\DangerousGoods\Listeners\SendSdsOnDeliveryNoteIssuedListener;
use Modules\DangerousGoods\Listeners\SendSdsOnInvoicePostedListener;
use Modules\DangerousGoods\Models\AdrDriverCertificate;
use Modules\DangerousGoods\Models\AdrMixedLoadingRule;
use Modules\DangerousGoods\Models\AdrUnCatalogEntry;
use Modules\DangerousGoods\Models\AdrVehicleProfile;
use Modules\DangerousGoods\Models\CustomerSdsDelivery;
use Modules\DangerousGoods\Models\DeliveryNoteAdrSummary;
use Modules\DangerousGoods\Models\ProductDangerousProfile;
use Modules\DangerousGoods\Models\SdsDocumentRevision;
use Modules\DangerousGoods\Policies\DangerousGoodsPolicy;
use Modules\Invoicing\Events\DeliveryNoteDispatching;
use Modules\Invoicing\Events\DeliveryNoteIssuedEvent;
use Modules\Invoicing\Events\InvoicePostedEvent;

/**
 * Mod 236 — dangerous goods (ADR / SDR / RID): UN catalogue, the 1,000 point rule (ADR 1.1.3.6), mixed loading (ADR 7.5.2), UFI / OPChim product data, the
 * tracked dispatch of the safety data sheets (REACH art. 31, OPChim art. 53-55) and the ADR documents of the delivery note (Issue #482).
 */
final class DangerousGoodsServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(AdrDictionary::class);

        $this->app->singleton(TunnelCodeResolver::class, static fn (): TunnelCodeResolver => new TunnelCodeResolver((array) config('dangerous_goods.tunnel_hierarchy')));
        $this->app->singleton(Adr1000PointsCalculator::class, static fn (): Adr1000PointsCalculator => Adr1000PointsCalculator::fromConfig((array) config('dangerous_goods')));
        $this->app->bind(DeliveryNoteAnnexProvider::class, DeliveryNoteAdrAnnex::class);
        $this->app->bind(AdrLoadAssessor::class, AdrLoadAssessmentAdapter::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
        $this->loadViewsFrom(__DIR__.'/../../resources/views', 'dangerous-goods');

        foreach ([
            AdrUnCatalogEntry::class, AdrMixedLoadingRule::class, ProductDangerousProfile::class, SdsDocumentRevision::class, CustomerSdsDelivery::class,
            AdrDriverCertificate::class, AdrVehicleProfile::class, DeliveryNoteAdrSummary::class,
        ] as $model) {
            Gate::policy($model, DangerousGoodsPolicy::class);
        }

        Event::listen(DeliveryNoteDispatching::class, GuardDeliveryNoteDispatchListener::class);
        Event::listen(DeliveryNoteIssuedEvent::class, SendSdsOnDeliveryNoteIssuedListener::class);
        Event::listen(InvoicePostedEvent::class, SendSdsOnInvoicePostedListener::class);
    }
}
