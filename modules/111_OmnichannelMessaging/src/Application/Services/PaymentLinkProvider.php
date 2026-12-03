<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Models\Invoice;
use Illuminate\Validation\ValidationException;
use Modules\Integrations\Models\PaymentLink;
use Modules\Integrations\Services\PaymentLinkService;
use Modules\OmnichannelMessaging\Application\Support\ResolvedEntity;

/**
 * The online payment link (TWINT, Stripe or the QR payment page of the company) of an open invoice: an open link is reused, otherwise the payment
 * link service of the Integrations module creates one. Records that cannot be paid online simply have none.
 */
class PaymentLinkProvider
{
    public function __construct(private readonly PaymentLinkService $links) {}

    public function available(ResolvedEntity $entity): bool
    {
        $invoice = $entity->model;

        return $invoice instanceof Invoice
            && $invoice->invoice_type !== 'proforma'
            && bccomp($invoice->outstandingAmount(), '0', 2) > 0
            && in_array($invoice->currency, ['EUR', 'CHF'], true);
    }

    public function linkFor(ResolvedEntity $entity): ?string
    {
        if (! $this->available($entity) || ! $entity->model instanceof Invoice) {
            return null;
        }

        $open = PaymentLink::query()->where('invoice_id', $entity->model->getKey())->where('status', 'open')->latest()->first();

        if ($open instanceof PaymentLink && is_string($open->url) && $open->url !== '') {
            return $open->url;
        }

        try {
            $url = $this->links->create($entity->model)->url;
        } catch (ValidationException) {
            return null;
        }

        return is_string($url) && $url !== '' ? $url : null;
    }
}
