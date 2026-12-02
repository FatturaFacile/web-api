<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Infrastructure\Gateways;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Http;
use Modules\PagoPaEbillHub\Application\Ports\AppIoNotifierInterface;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * App IO REST client: checks that the debtor has the app (profile lookup) and creates a message with the payment data (notice number, amount, due date).
 */
final class HttpAppIoNotifier implements AppIoNotifierInterface
{
    public function notify(PagoPaIntermediaryConfig $config, PagoPaDebtPosition $position, string $subject, string $markdown): string
    {
        if ($config->app_io_api_key === null || $config->app_io_api_key === '' || $config->app_io_service_id === null) {
            throw HubException::because('app_io_not_configured');
        }

        $base = rtrim((string) config('pagopa_ebill.app_io_base_url'), '/');
        $client = Http::timeout(15)->acceptJson()->asJson()->withHeaders(['Ocp-Apim-Subscription-Key' => $config->app_io_api_key]);

        try {
            $profile = $client->post($base.'/messages/profile', ['fiscal_code' => $position->debtor_fiscal_code]);

            if ($profile->status() === 404 || ($profile->successful() && $profile->json('sender_allowed') === false)) {
                throw HubException::because('app_io_recipient_unknown');
            }

            $response = $client->post($base.'/messages', [
                'fiscal_code' => $position->debtor_fiscal_code,
                'content' => [
                    'subject' => mb_substr($subject, 0, 120),
                    'markdown' => str_pad($markdown, 80, ' '),
                    'payment_data' => [
                        'amount' => $position->amount_cents,
                        'notice_number' => $position->notice_number,
                        'invalid_after_due_date' => true,
                    ],
                    'due_date' => $position->due_date->endOfDay()->toIso8601String(),
                ],
            ]);
        } catch (ConnectionException $e) {
            throw HubException::because('gateway_error', ['reason' => $e->getMessage()], 502);
        }

        if (! $response->successful()) {
            throw HubException::because('gateway_error', ['http_status' => $response->status()], 502);
        }

        return (string) $response->json('id');
    }
}
