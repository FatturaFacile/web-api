<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Providers;

use App\Models\User;
use Illuminate\Support\Facades\Broadcast;
use Illuminate\Support\ServiceProvider;
use Modules\OmnichannelMessaging\Domain\Telecom\ChUfcomLcsalOptInStrategy;
use Modules\OmnichannelMessaging\Domain\Telecom\E164PhoneNumberNormalizer;
use Modules\OmnichannelMessaging\Domain\Telecom\GenericInternationalStrategy;
use Modules\OmnichannelMessaging\Domain\Telecom\ItAgcomAliasSmsGdprStrategy;
use Modules\OmnichannelMessaging\Domain\Telecom\SmsSegmentCalculator;
use Modules\OmnichannelMessaging\Domain\Telecom\TelecomStrategyResolver;
use Modules\OmnichannelMessaging\Gateways\GatewayResolver;
use Modules\OmnichannelMessaging\Gateways\SmsGatewayAdapter;
use Modules\OmnichannelMessaging\Gateways\TelegramBotGateway;
use Modules\OmnichannelMessaging\Gateways\WhatsAppCloudApiGateway;

/**
 * Mod 143 — omnichannel messaging (Issue #389): WhatsApp Business (Meta Cloud API), Telegram bot and SMS gateways (Swisscom, Skebby, Twilio) with
 * interactive notifications, invoice and QR-bill dispatch, appointment confirmation, a shared inbox, the Swiss (UCA/LCSl, nLPD) and Italian (AGCOM,
 * GDPR) telecom and privacy strategies and the cascade fallback to SMS.
 */
final class OmnichannelMessagingServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(E164PhoneNumberNormalizer::class);
        $this->app->singleton(SmsSegmentCalculator::class);
        $this->app->singleton(ChUfcomLcsalOptInStrategy::class);
        $this->app->singleton(ItAgcomAliasSmsGdprStrategy::class);
        $this->app->singleton(GenericInternationalStrategy::class);
        $this->app->singleton(TelecomStrategyResolver::class);
        $this->app->singleton(WhatsAppCloudApiGateway::class);
        $this->app->singleton(TelegramBotGateway::class);
        $this->app->singleton(SmsGatewayAdapter::class);
        $this->app->singleton(GatewayResolver::class);

    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        Broadcast::channel('tenant.{tenantId}.omnichannel', static function (User $user, string $tenantId): bool {
            return $user->tenants()->where('tenants.id', $tenantId)->whereNull('tenant_user.suspended_at')->exists();
        });
    }
}
