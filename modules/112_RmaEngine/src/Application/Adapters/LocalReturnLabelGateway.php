<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Adapters;

use App\Enums\BarcodeType;
use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Inventory\BarcodeService;
use App\Support\Portal\CarrierTrackingUrl;
use Modules\RmaEngine\Application\Contracts\ReturnLabelGateway;
use Modules\RmaEngine\Application\Support\ReturnLabel;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Prepaid return waybills for Swiss Post, DHL, BRT and GLS. Until a carrier API contract is configured the waybill is issued locally: a tracking
 * number in the numbering scheme of the carrier, the public tracking page of the carrier and a printable label with the scannable Code 128 barcode
 * of the RMA number (read by the mobile WMS scanner at the receiving dock) and of the tracking number.
 */
final readonly class LocalReturnLabelGateway implements ReturnLabelGateway
{
    private const array Carriers = [
        'swiss_post' => 'Swiss Post',
        'dhl' => 'DHL',
        'brt' => 'BRT',
        'gls' => 'GLS',
    ];

    /** Digits of the tracking number of each carrier. */
    private const array TrackingDigits = ['swiss_post' => 16, 'dhl' => 10, 'brt' => 12, 'gls' => 11];

    public function __construct(private BarcodeService $barcodes) {}

    public function carriers(): array
    {
        return self::Carriers;
    }

    public function generate(RmaAuthorization $rma, string $carrierCode): ReturnLabel
    {
        if (! isset(self::Carriers[$carrierCode])) {
            throw RmaError::on('carrier_code', 'label.carrier_unsupported', ['carrier' => $carrierCode]);
        }

        $digits = self::TrackingDigits[$carrierCode];
        $number = '';

        while (strlen($number) < $digits) {
            $number .= (string) random_int(0, 9);
        }

        $tracking = $carrierCode === 'swiss_post' ? '99'.$number : $number;
        $name = self::Carriers[$carrierCode];

        return new ReturnLabel($carrierCode, $name, $tracking, $rma->rma_number, CarrierTrackingUrl::for($name, $tracking));
    }

    public function render(RmaAuthorization $rma): string
    {
        if ($rma->carrier_code === null || $rma->tracking_number === null) {
            throw RmaError::on('carrier_code', 'label.not_generated');
        }

        $customer = Contact::query()->find($rma->customer_id);
        $tenant = Tenant::query()->find($rma->tenant_id);
        $sender = $customer === null ? '' : trim((string) ($customer->company_name ?: ($customer->first_name.' '.$customer->last_name)));
        $recipient = $tenant === null ? '' : (string) ($tenant->legal_name ?: $tenant->name);
        $carrier = self::Carriers[$rma->carrier_code] ?? strtoupper($rma->carrier_code);

        return '<div class="rma-label" style="font-family:Arial,sans-serif;width:420px;border:2px solid #000;padding:16px">'
            .'<h1 style="margin:0 0 8px">'.e($carrier).' - '.e(__('rma_errors.label.title')).'</h1>'
            .'<p><strong>'.e(__('rma_errors.label.from')).':</strong> '.e($sender).'<br><strong>'.e(__('rma_errors.label.to')).':</strong> '.e($recipient).'</p>'
            .'<p><strong>RMA:</strong> '.e($rma->rma_number).'</p>'.$this->barcode($rma->rma_number)
            .'<p><strong>'.e(__('rma_errors.label.tracking')).':</strong> '.e($rma->tracking_number).'</p>'.$this->barcode($rma->tracking_number)
            .'</div>';
    }

    private function barcode(string $value): string
    {
        return (string) preg_replace('/^<\?xml[^>]*\?>\s*/', '', $this->barcodes->svg(BarcodeType::Code128, $value));
    }
}
