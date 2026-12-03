<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\PrintDesigner\Application\Handlers\RenderDocumentToPdfOrZplHandler;
use Modules\PrintDesigner\Application\Rendering\EscPosRenderer;
use Modules\PrintDesigner\Application\Rendering\PdfRenderer;
use Modules\PrintDesigner\Application\Rendering\RenderContextFactory;
use Modules\PrintDesigner\Application\Rendering\ZplRenderer;
use Modules\PrintDesigner\Application\Services\DocumentLookupService;
use Modules\PrintDesigner\Application\Services\TemplateValidationService;
use Modules\PrintDesigner\Domain\Services\Compliance\ChSixQrBillStyleGuideValidatorStrategy;
use Modules\PrintDesigner\Domain\Services\Compliance\ItFatturaPaCourtesyCopyDdtStrategy;
use Modules\PrintDesigner\Domain\Services\Compliance\LayoutComplianceChecker;
use Modules\PrintDesigner\Infrastructure\DeliveryNoteDocumentResolver;
use Modules\PrintDesigner\Infrastructure\InvoiceDocumentResolver;
use Modules\PrintDesigner\Infrastructure\SampleDocumentFactory;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use Modules\PrintDesigner\Models\PrintDocumentTemplateVersion;
use Modules\PrintDesigner\Models\ProtectedRegulatoryZone;
use Modules\PrintDesigner\Models\TemplateDataBindingField;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;
use Modules\PrintDesigner\Policies\PrintDesignerPolicy;

/**
 * Mod 142 — print engine and visual document designer: millimetre WYSIWYG templates for invoices, quotes, DDT, dunning letters, payslips and thermal labels
 * with protected regulatory zones (Swiss QR-bill payment part, Italian courtesy footer), version history, multi-brand letterheads and PDF, ZPL II and ESC/POS
 * rendering in the language of the recipient (Issue #388).
 */
final class PrintDesignerServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(LayoutComplianceChecker::class, static fn (): LayoutComplianceChecker => new LayoutComplianceChecker([
            new ChSixQrBillStyleGuideValidatorStrategy,
            new ItFatturaPaCourtesyCopyDdtStrategy,
        ]));

        // The stored documents a template can be rendered with.
        $this->app->bind(DocumentLookupService::class, fn ($app): DocumentLookupService => new DocumentLookupService([
            $app->make(InvoiceDocumentResolver::class),
            $app->make(DeliveryNoteDocumentResolver::class),
        ]));
        $this->app->bind(RenderDocumentToPdfOrZplHandler::class, fn ($app): RenderDocumentToPdfOrZplHandler => new RenderDocumentToPdfOrZplHandler(
            [$app->make(InvoiceDocumentResolver::class), $app->make(DeliveryNoteDocumentResolver::class)],
            $app->make(SampleDocumentFactory::class),
            $app->make(RenderContextFactory::class),
            $app->make(TemplateValidationService::class),
            $app->make(PdfRenderer::class),
            $app->make(ZplRenderer::class),
            $app->make(EscPosRenderer::class),
        ));
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([PrintDocumentTemplate::class, PrintDocumentTemplateVersion::class, ProtectedRegulatoryZone::class, TemplateDataBindingField::class, TenantLetterheadProfile::class] as $model) {
            Gate::policy($model, PrintDesignerPolicy::class);
        }
    }
}
