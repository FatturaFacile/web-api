<?php

declare(strict_types=1);

namespace Modules\CustomFields\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\CustomFields\Application\Services\CustomFieldCatalog;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Models\CustomFieldDefinition;
use Modules\CustomFields\Models\CustomFormLayout;
use Modules\CustomFields\Models\PrintTemplate;
use Modules\CustomFields\Policies\CustomFieldsPolicy;

/**
 * Mod 010 (Issue #254): no-code custom fields (typed, validated, filterable, with safe formulas and entity references) for customers, products, quotes,
 * invoices and delivery notes; the form builder layouts; and the print / PDF template designer with Chromium or dompdf rendering, Swiss QR-bill block and
 * JSON export / import of templates.
 */
final class CustomFieldsServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->scoped(CustomFieldCatalog::class);
        $this->app->singleton(CustomFieldsDictionary::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([CustomFieldDefinition::class, CustomFormLayout::class, PrintTemplate::class] as $model) {
            Gate::policy($model, CustomFieldsPolicy::class);
        }

        // A definition that is created, changed, archived or restored is live for the next lookup, in this request as well.
        $flush = static fn () => app(CustomFieldCatalog::class)->flush();
        CustomFieldDefinition::saved($flush);
        CustomFieldDefinition::deleted($flush);
        CustomFieldDefinition::restored($flush);
    }
}
