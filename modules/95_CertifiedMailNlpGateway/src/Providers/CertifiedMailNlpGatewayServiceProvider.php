<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSessionFactory;
use Modules\CertifiedMailNlpGateway\Application\Services\EntityDirectory;
use Modules\CertifiedMailNlpGateway\Console\CheckCertifiedMailEscalationsCommand;
use Modules\CertifiedMailNlpGateway\Console\SyncCertifiedMailCommand;
use Modules\CertifiedMailNlpGateway\Domain\Contracts\NlpEnhancer;
use Modules\CertifiedMailNlpGateway\Domain\Contracts\SignatureVerifier;
use Modules\CertifiedMailNlpGateway\Infrastructure\Connectors\SocketImapSessionFactory;
use Modules\CertifiedMailNlpGateway\Infrastructure\Crypto\Pkcs7SignatureVerifier;
use Modules\CertifiedMailNlpGateway\Infrastructure\Nlp\NullNlpEnhancer;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessageAttachment;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReceipt;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReplyTemplate;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;
use Modules\CertifiedMailNlpGateway\Policies\CertifiedMailPolicy;

/**
 * Mod 306 — Mail-to-ERP NLP gateway for certified mail (Issue #552): Italian PEC / REM and the Swiss recognized platforms IncaMail and PrivaSphere. Reads the
 * certified mailboxes, preserves the envelope (.eml, postacert.eml, daticert.xml, .p7s) with its signature verdict, reads the act in Italian, German,
 * French and English, matches the ERP records, computes the peremptory deadlines from the legal delivery receipt, escalates the acts nobody took charge of
 * and hands the cryptographic bundle to the digital preservation (Mod 025).
 */
final class CertifiedMailNlpGatewayServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(EntityDirectory::class);
        $this->app->bind(ImapSessionFactory::class, SocketImapSessionFactory::class);
        $this->app->bind(SignatureVerifier::class, Pkcs7SignatureVerifier::class);
        $this->app->bind(NlpEnhancer::class, NullNlpEnhancer::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            CertifiedMailAccount::class, CertifiedMessage::class, CertifiedMessageAttachment::class, CertifiedReceipt::class, ExtractedLegalDeadline::class, CertifiedReplyTemplate::class,
        ] as $model) {
            Gate::policy($model, CertifiedMailPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([SyncCertifiedMailCommand::class, CheckCertifiedMailEscalationsCommand::class]);
        }
    }
}
