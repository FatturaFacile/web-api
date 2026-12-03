<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use App\Models\Contact;
use App\Models\Invoice;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Modules\PagoPaEbillHub\Domain\Enums\FallbackChannel;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Mail\EbillQrBillFallbackMail;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\PagoPaEbillHub\Models\EbillPostalDispatch;
use Modules\SwissEbill\Application\Services\EbillCourtesyPdfService;
use Modules\SwissEbill\Domain\Enums\EbillEventSource;
use Modules\SwissEbill\Models\EbillTransmission;

/**
 * The channel that carries the invoice when the eBill does not: the invoice PDF with its Swiss QR-bill payment slip goes by e-mail to the customer
 * and/or into the postal print queue (Mod 190), as the biller profile configures. The transmission keeps what was done and when, so the fallback runs
 * once and the monitor shows it.
 */
final class EbillFallbackExecutor
{
    public function __construct(private readonly EbillCourtesyPdfService $pdfs) {}

    /**
     * @param  string  $reason  not_subscribed, rejected, not_approved, forced (stored on the timeline)
     * @return array{method: string, email_sent: bool, postal_queued: bool}
     *
     * @throws HubException fallback_already_executed (409), fallback_recipient_missing (422)
     */
    public function execute(EbillTransmission $transmission, EbillBillerProfile $profile, string $reason): array
    {
        if ($transmission->fallback_executed_at !== null) {
            throw HubException::because('fallback_already_executed', [], 409);
        }

        $invoice = Invoice::query()->with(['contact.addresses'])->findOrFail($transmission->invoice_id);
        $contact = $invoice->contact;
        $channel = $profile->fallback_channel;
        $emailSent = false;
        $postalQueued = false;

        if ($contact === null) {
            throw HubException::because('fallback_recipient_missing');
        }

        $pdf = $this->pdfs->render($invoice);

        if (in_array($channel, [FallbackChannel::EmailQrBill, FallbackChannel::Both], true)) {
            $email = trim((string) $contact->email);

            if ($email === '' && $channel === FallbackChannel::EmailQrBill) {
                throw HubException::because('fallback_recipient_missing');
            }

            if ($email !== '') {
                Mail::to($email)->send(new EbillQrBillFallbackMail((string) $invoice->invoice_number, $profile->biller_name, $pdf['content'], $pdf['filename'], $this->name($contact)));
                $emailSent = true;
            }
        }

        if (in_array($channel, [FallbackChannel::PostalMod190, FallbackChannel::Both], true)) {
            $this->queuePostal($transmission, $profile, $invoice, $contact, $pdf);
            $postalQueued = true;
        }

        $transmission->forceFill([
            'fallback_method' => $channel->value,
            'fallback_executed_at' => now(),
            'fallback_reference' => mb_substr(($emailSent ? 'email' : '').($emailSent && $postalQueued ? '+' : '').($postalQueued ? 'postal' : ''), 0, 120),
        ])->save();
        $transmission->appendEvent('fallback_triggered', EbillEventSource::System, null, null, ['reason' => $reason, 'channel' => $channel->value, 'email_sent' => $emailSent, 'postal_queued' => $postalQueued]);

        return ['method' => $channel->value, 'email_sent' => $emailSent, 'postal_queued' => $postalQueued];
    }

    /**
     * @param  array{content: string, filename: string, sha256: string, size: int}  $pdf
     */
    private function queuePostal(EbillTransmission $transmission, EbillBillerProfile $profile, Invoice $invoice, Contact $contact, array $pdf): void
    {
        $path = 'ebill/postal/'.($invoice->tenant_id ?? 'global').'/'.$transmission->id.'.pdf';
        Storage::disk((string) config('pagopa_ebill.disk', 'local'))->put($path, $pdf['content']);
        $address = $contact->addresses->firstWhere('type', 'billing') ?? $contact->addresses->firstWhere('is_default', true) ?? $contact->addresses->first();

        EbillPostalDispatch::query()->create([
            'tenant_id' => $invoice->tenant_id,
            'invoice_id' => $invoice->id,
            'customer_id' => $contact->id,
            'biller_profile_id' => $profile->id,
            'transmission_id' => $transmission->id,
            'status' => 'queued',
            'pdf_path' => $path,
            'recipient_address' => $address === null ? ['name' => $this->name($contact)] : [
                'name' => $address->recipient_name ?: $this->name($contact),
                'street' => trim($address->street.' '.$address->house_number),
                'postal_code' => $address->postal_code,
                'city' => $address->city,
                'country' => $address->country,
            ],
            'queued_at' => now(),
        ]);
    }

    private function name(Contact $contact): string
    {
        return trim((string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name)));
    }
}
