<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Commands;

use App\Models\Invoice;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\PagoPaEbillHub\Application\Queries\VerifyEbillRecipientSubscriptionQuery;
use Modules\PagoPaEbillHub\Application\Services\EbillFallbackExecutor;
use Modules\PagoPaEbillHub\Application\Services\EbillHubDeliveryService;
use Modules\PagoPaEbillHub\Application\Services\EbillRecipientDirectoryService;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\PagoPaEbillHub\Models\EbillRecipientSubscription;
use Modules\SwissEbill\Application\Services\EbillTransmissionLifecycle;
use Modules\SwissEbill\Domain\Enums\EbillEventSource;
use Modules\SwissEbill\Domain\Enums\EbillTransmissionStatus;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Domain\Repositories\EbillTransmissionRepositoryInterface;
use Modules\SwissEbill\Infrastructure\Xml\EbillPayloadBuilderService;
use Modules\SwissEbill\Models\EbillTransmission;

/**
 * The multi-biller dispatch of an invoice:
 *
 *  1. the biller profile is the one the caller names, else the one of the invoice's company, else the one whose IBAN is on the invoice, else the only
 *     active profile of the group;
 *  2. the recipient directory of the biller's network is asked (cached) whether the customer takes eBills;
 *  3. a subscribed recipient gets the structured eBill (XML + courtesy PDF with the QR-bill) with the credentials of that biller;
 *  4. anything else - not subscribed, blocked, no identifier, or a forced fallback - goes straight to the fallback channel of the biller, recorded as a
 *     cancelled transmission with the fallback data, so the monitor shows it and the eBill can still be sent later.
 * A debtor rejection or a missing approval later triggers the same fallback (see TriggerFallbackOnEbillRejected and EbillHubSyncService).
 */
final class DispatchEbillWithQrFallbackHandler
{
    public function __construct(
        private readonly EbillRecipientDirectoryService $directory,
        private readonly EbillPayloadBuilderService $builder,
        private readonly EbillTransmissionLifecycle $lifecycle,
        private readonly EbillTransmissionRepositoryInterface $transmissions,
        private readonly EbillHubDeliveryService $delivery,
        private readonly EbillFallbackExecutor $fallback,
    ) {}

    /**
     * @return array{transmission: EbillTransmission, channel: string, fallback: array{method: string, email_sent: bool, postal_queued: bool}|null}
     *
     * @throws HubException biller_profile_required, biller_inactive, already_transmitted (409), gateway_error (502), fallback_recipient_missing
     * @throws EbillException the EbillValidationException that lists every datum the invoice or the biller still lacks
     */
    public function handle(DispatchEbillWithQrFallbackCommand $command): array
    {
        $invoice = Invoice::query()->with(['tenant', 'contact.addresses', 'items'])->findOrFail($command->invoiceId);
        $profile = $this->profile($invoice, $command->billerProfileId);

        if (! $profile->active) {
            throw HubException::because('biller_inactive');
        }

        if ($this->transmissions->activeForInvoice($invoice->id) !== null) {
            throw HubException::because('already_transmitted', [], 409);
        }

        $subscription = $command->forceFallback ? null : $this->subscription($invoice, $profile);

        if ($subscription === null || ! $subscription->canReceiveEbill()) {
            return $this->fallbackOnly($invoice, $profile, $command->forceFallback ? 'forced' : 'not_subscribed', $command->userId);
        }

        $key = 'hub-'.$invoice->id.'-'.Str::lower(Str::random(12));
        // The payload is built (and validated) before anything is stored: an incomplete invoice leaves no transmission behind.
        $payload = $this->builder->build($invoice, $profile->toGatewaySetting(), $key);

        $transmission = DB::transaction(function () use ($invoice, $profile, $payload, $key, $command): EbillTransmission {
            $created = EbillTransmission::query()->create([
                'tenant_id' => $invoice->tenant_id,
                'invoice_id' => $invoice->id,
                'contact_id' => $invoice->contact_id,
                'biller_profile_id' => $profile->id,
                'status' => EbillTransmissionStatus::Draft->value,
                'channel_type' => $payload->channelType->value,
                'idempotency_key' => $key,
                'biller_id' => $payload->billerId,
                'recipient_id' => $payload->recipientId,
                'invoice_amount' => $invoice->total_gross,
                'currency' => $invoice->currency,
                'ebinterface_version' => $payload->version,
                'xml_payload' => $payload->xml,
                'xml_sha256' => $payload->xmlSha256,
                'pdf_sha256' => $payload->pdfSha256,
                'pdf_size_bytes' => $payload->pdfSizeBytes,
                'created_by' => $command->userId,
            ]);

            $created->appendEvent('prepared', EbillEventSource::System, null, EbillTransmissionStatus::Draft, ['biller_profile_id' => $profile->id], null, null, $command->userId);

            return $this->lifecycle->transition($created, EbillTransmissionStatus::Queued, EbillEventSource::User, [], ['biller_profile_id' => $profile->id], null, null, $command->userId);
        });

        // The network call happens outside the transaction: a refused or lost call never rolls the prepared transmission back.
        return ['transmission' => $this->delivery->deliver($transmission, $profile), 'channel' => 'ebill', 'fallback' => null];
    }

    /**
     * Sends the transmission of a rejected or stalled eBill, or one the user chose, through the fallback channel.
     *
     * @return array{method: string, email_sent: bool, postal_queued: bool}
     */
    public function fallbackFor(EbillTransmission $transmission, string $reason): array
    {
        $profile = EbillBillerProfile::query()->findOrFail((string) $transmission->biller_profile_id);

        return $this->fallback->execute($transmission, $profile, $reason);
    }

    /**
     * @return array{transmission: EbillTransmission, channel: string, fallback: array{method: string, email_sent: bool, postal_queued: bool}|null}
     */
    private function fallbackOnly(Invoice $invoice, EbillBillerProfile $profile, string $reason, ?string $userId): array
    {
        $transmission = DB::transaction(function () use ($invoice, $profile, $userId): EbillTransmission {
            $created = EbillTransmission::query()->create([
                'tenant_id' => $invoice->tenant_id,
                'invoice_id' => $invoice->id,
                'contact_id' => $invoice->contact_id,
                'biller_profile_id' => $profile->id,
                'status' => EbillTransmissionStatus::Draft->value,
                'idempotency_key' => 'hub-fb-'.$invoice->id.'-'.Str::lower(Str::random(12)),
                'biller_id' => $profile->biller_id,
                'recipient_id' => (string) ($invoice->contact?->ebill_recipient_id ?: 'none'),
                'invoice_amount' => $invoice->total_gross,
                'currency' => $invoice->currency,
                'created_by' => $userId,
            ]);

            return $this->lifecycle->transition($created, EbillTransmissionStatus::Cancelled, EbillEventSource::System, [], ['reason' => 'fallback_only'], null, null, $userId);
        });

        return ['transmission' => $transmission, 'channel' => 'fallback', 'fallback' => $this->fallback->execute($transmission, $profile, $reason)];
    }

    private function subscription(Invoice $invoice, EbillBillerProfile $profile): ?EbillRecipientSubscription
    {
        try {
            return $this->directory->verify(new VerifyEbillRecipientSubscriptionQuery($profile->id, (string) $invoice->contact_id));
        } catch (HubException $e) {
            // A customer without any identifier cannot be an eBill recipient: the fallback carries the invoice.
            if ($e->errorCode() === 'lookup_identifier_missing') {
                return null;
            }

            throw $e;
        }
    }

    /**
     * @throws HubException biller_profile_required, biller_not_found
     */
    private function profile(Invoice $invoice, ?string $explicitId): EbillBillerProfile
    {
        if ($explicitId !== null) {
            return EbillBillerProfile::query()->find($explicitId) ?? throw HubException::because('biller_not_found', [], 404);
        }

        $active = EbillBillerProfile::query()->where('active', true)->get();
        $company = $invoice->getAttribute('company_id');

        if ($company !== null) {
            $byCompany = $active->where('company_id', $company);

            if ($byCompany->count() === 1) {
                return $byCompany->first();
            }
        }

        $iban = strtoupper((string) preg_replace('/\s+/', '', (string) $invoice->bank_iban));

        if ($iban !== '') {
            $byIban = $active->filter(static fn (EbillBillerProfile $profile): bool => in_array($iban, [(string) $profile->default_iban, (string) $profile->default_qr_iban], true));

            if ($byIban->count() === 1) {
                return $byIban->first();
            }
        }

        if ($active->count() === 1) {
            return $active->first();
        }

        throw HubException::because('biller_profile_required');
    }
}
