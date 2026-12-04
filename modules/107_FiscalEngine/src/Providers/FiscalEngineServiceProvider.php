<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Providers;

use Illuminate\Contracts\Foundation\Application;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\FiscalEngine\Contracts\FiscalRuleLookupInterface;
use Modules\FiscalEngine\Engines\FiscalEngineFactory;
use Modules\FiscalEngine\Engines\ItalianFiscalEngine;
use Modules\FiscalEngine\Engines\SwissFiscalEngine;
use Modules\FiscalEngine\Models\FiscalRule;
use Modules\FiscalEngine\Policies\FiscalRulePolicy;
use Modules\FiscalEngine\Repositories\FiscalRuleRepository;
use Modules\FiscalEngine\Signature\DocumentTrustSignatureTimestamper;
use Modules\FiscalEngine\Xml\Adapters\EbillSchemaAdapter;
use Modules\FiscalEngine\Xml\Adapters\FatturaPaSchemaAdapter;
use Modules\FiscalEngine\Xml\Adapters\LipeSchemaAdapter;
use Modules\FiscalEngine\Xml\Adapters\Pain001SchemaAdapter;
use Modules\FiscalEngine\Xml\Adapters\Pain008SchemaAdapter;
use Modules\FiscalEngine\Xml\Adapters\SuisseTaxSchemaAdapter;
use Modules\FiscalEngine\Xml\Validators\PagoPaReceiptValidator;
use Modules\FiscalEngine\Xml\Validators\PagoPaReportingFlowValidator;
use Modules\FiscalEngine\Xml\Validators\XbrlInstanceValidator;
use Modules\FiscalEngine\Xml\XmlPreflightPipeline;
use Modules\FiscalEngine\Xml\XmlSchemaValidatorRegistry;
use Modules\SDI\Contracts\SignatureTimestamperInterface;

/**
 * Mod 107 — shared fiscal engine: country strategies (Switzerland, Italy) over an effective-dated rule table, the preventive XML
 * schema pipeline with the adapter registry, and the RFC 3161 bridge for the SDI -T signatures.
 */
final class FiscalEngineServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->bind(FiscalRuleLookupInterface::class, FiscalRuleRepository::class);

        $this->app->singleton(FiscalEngineFactory::class, static fn (Application $app): FiscalEngineFactory => new FiscalEngineFactory([
            $app->make(SwissFiscalEngine::class),
            $app->make(ItalianFiscalEngine::class),
        ]));

        $this->app->singleton(XmlSchemaValidatorRegistry::class, static fn (Application $app): XmlSchemaValidatorRegistry => new XmlSchemaValidatorRegistry([
            $app->make(FatturaPaSchemaAdapter::class),
            $app->make(LipeSchemaAdapter::class),
            $app->make(SuisseTaxSchemaAdapter::class),
            $app->make(EbillSchemaAdapter::class),
            $app->make(Pain001SchemaAdapter::class),
            $app->make(Pain008SchemaAdapter::class),
            $app->make(PagoPaReceiptValidator::class),
            $app->make(PagoPaReportingFlowValidator::class),
            $app->make(XbrlInstanceValidator::class),
        ]));

        $this->app->singleton(XmlPreflightPipeline::class);

        if ((bool) config('fiscal_engine.signature_timestamp.enabled', false)) {
            $this->app->bind(SignatureTimestamperInterface::class, DocumentTrustSignatureTimestamper::class);
        }
    }

    public function boot(): void
    {
        Gate::policy(FiscalRule::class, FiscalRulePolicy::class);
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');
    }
}
