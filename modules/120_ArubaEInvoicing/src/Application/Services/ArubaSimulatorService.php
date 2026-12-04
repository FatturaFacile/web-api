<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use Illuminate\Validation\ValidationException;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaNotificationType;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * SDI simulator of the demo environment (chapter 15): makes Aruba "receive" an invoice for the account and "answer" a transmitted invoice with any
 * notification, so the whole cycle can be tested without the real SDI. Never available in production.
 */
final class ArubaSimulatorService
{
    public function __construct(
        private readonly ArubaClient $client,
        private readonly ArubaSyncService $sync,
    ) {}

    /**
     * @return array<string, mixed> the answer of Aruba (invoiceFileName ...)
     *
     * @throws ArubaApiException when the environment is not the demo one
     */
    public function simulateReceivedInvoice(ArubaConfiguration $configuration, ?string $country, ?string $vatCode, ?string $fiscalCode): array
    {
        $info = (array) ($configuration->user_info ?? []);
        $country = strtoupper((string) ($country ?: $configuration->sender_country_code ?: ($info['countryCode'] ?? 'IT')));
        $vatCode = (string) ($vatCode ?: $configuration->sender_vat_code ?: ($info['vatCode'] ?? ''));

        if ($vatCode === '') {
            throw ValidationException::withMessages(['vatcode_receiver' => __('aruba.errors.simulator_vat_required')]);
        }

        return $this->client->simulateInvoiceIn($configuration, $country, $vatCode, $fiscalCode ?: ($info['fiscalCode'] ?? null));
    }

    /**
     * @return array{answer: array<string, mixed>, notifications_synced: int}
     *
     * @throws ValidationException when the notification type is not one of the simulator
     * @throws ArubaApiException when the environment is not the demo one or Aruba refuses
     */
    public function simulateNotification(ArubaConfiguration $configuration, ArubaTransmission $transmission, string $type): array
    {
        if (! in_array($type, ArubaNotificationType::simulable(), true)) {
            throw ValidationException::withMessages(['notification_type' => __('aruba.errors.invalid_simulated_notification')]);
        }

        $answer = $this->client->simulateNotificationOut($configuration, $transmission->filename, $type);
        $synced = 0;

        try {
            // The notification may not be there yet (Aruba also sends a callback): the next sync finds it.
            $synced = $this->sync->syncNotifications($configuration, $transmission);
        } catch (ArubaApiException $e) {
            if (! $e->isRetryable() && $e->category !== ArubaApiException::NotFound) {
                throw $e;
            }
        }

        return ['answer' => $answer, 'notifications_synced' => $synced];
    }
}
