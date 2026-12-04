<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Handlers;

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use DateTimeImmutable;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Notification;
use Modules\ConsignmentStock\Application\Commands\EnforceStatutory365DaysConsignmentDeadlineCommand;
use Modules\ConsignmentStock\Application\Services\ConsumptionPoster;
use Modules\ConsignmentStock\Domain\Enums\DeclarationType;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Domain\Fiscal\FiscalStrategyResolver;
use Modules\ConsignmentStock\Domain\Services\TrafficLightClassifier;
use Modules\ConsignmentStock\Domain\ValueObjects\Allocation;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use Modules\ConsignmentStock\Notifications\ConsignmentDeadlineNotification;
use Throwable;

/**
 * Daily enforcement of the statutory deadline of the active company: the notifications at 30 and 7 days before and, at the deadline, the invoice of the taxable
 * event citing the original DDT where the law requires it (Italy / EU) or the agreement asks for it (auto_invoice_on_expiry).
 */
final class EnforceStatutoryDeadlineHandler
{
    /** Roles of the company members that follow the consignment deadlines. */
    private const array ROLES = ['owner', 'admin', 'accountant', 'operations_manager', 'cfo', 'sales'];

    public function __construct(
        private readonly TrafficLightClassifier $traffic,
        private readonly FiscalStrategyResolver $strategies,
        private readonly ConsumptionPoster $poster,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array{alerted_30: int, alerted_7: int, expired_lots: int, invoiced_lots: int, declarations: list<string>, failures: int}
     */
    public function handle(EnforceStatutory365DaysConsignmentDeadlineCommand $command): array
    {
        $today = ($command->today ?? new DateTimeImmutable('today'))->setTime(0, 0);
        $summary = ['alerted_30' => 0, 'alerted_7' => 0, 'expired_lots' => 0, 'invoiced_lots' => 0, 'declarations' => [], 'failures' => 0];

        $lots = ConsignmentStockLotPosition::query()
            ->with('agreement')
            ->whereIn('status', LotStatus::openValues())
            ->where('remaining_open_qty_at_partner', '>', 0)
            ->orderBy('statutory_1year_deadline_date')
            ->get();

        $expiredByAgreement = [];

        foreach ($lots as $lot) {
            $agreement = $lot->agreement;

            if ($agreement === null) {
                continue;
            }

            $days = $this->traffic->daysRemaining($today, $lot->statutory_1year_deadline_date->toDateTimeImmutable());

            if ($days <= 0) {
                $summary['expired_lots']++;
                $expiredByAgreement[(string) $agreement->id][] = $lot;

                continue;
            }

            if ($days <= TrafficLightClassifier::RED_DAYS && $lot->notified_7d_at === null) {
                $this->notify(ConsignmentDeadlineNotification::StageDays7, $lot, $days, false);
                $lot->forceFill(['notified_7d_at' => now(), 'notified_30d_at' => $lot->notified_30d_at ?? now()])->save();
                $summary['alerted_7']++;
            } elseif ($days <= TrafficLightClassifier::AMBER_DAYS && $days > TrafficLightClassifier::RED_DAYS && $lot->notified_30d_at === null) {
                $this->notify(ConsignmentDeadlineNotification::StageDays30, $lot, $days, false);
                $lot->forceFill(['notified_30d_at' => now()])->save();
                $summary['alerted_30']++;
            }
        }

        foreach ($expiredByAgreement as $agreementLots) {
            $agreement = $agreementLots[0]->agreement;
            $strategy = $this->strategies->for($agreement->fiscal_jurisdiction);
            $invoice = $strategy->expiryInvoiceIsMandatory() || $agreement->auto_invoice_on_expiry;

            if (! $invoice) {
                foreach ($agreementLots as $lot) {
                    if ($lot->notified_7d_at === null) {
                        $this->notify(ConsignmentDeadlineNotification::StageExpired, $lot, $this->traffic->daysRemaining($today, $lot->statutory_1year_deadline_date->toDateTimeImmutable()), false);
                        $lot->forceFill(['notified_7d_at' => now(), 'notified_30d_at' => $lot->notified_30d_at ?? now()])->save();
                    }
                }

                continue;
            }

            try {
                $declaration = $this->poster->post(
                    $agreement,
                    array_map(static fn (ConsignmentStockLotPosition $lot): Allocation => new Allocation(
                        (string) $lot->id, $lot->product_id, $lot->remaining_open_qty_at_partner, $lot->agreed_unit_price_at_delivery, $lot->tax_rate,
                        $lot->source_ddt_number, $lot->source_ddt_date?->toDateString(), $lot->batch_or_serial_number,
                    ), $agreementLots),
                    DeclarationType::ExpiryAutoInvoice,
                    $today->format('Y-m-d'),
                    null,
                    null,
                    expireLots: true,
                );

                $summary['declarations'][] = (string) $declaration->id;
                $summary['invoiced_lots'] += count($agreementLots);

                foreach ($agreementLots as $lot) {
                    $this->notify(ConsignmentDeadlineNotification::StageExpired, $lot, 0, true);
                }
            } catch (Throwable $exception) {
                $summary['failures']++;
                Log::warning('Consignment lot not invoiced at the statutory deadline.', ['agreement_id' => (string) $agreement->id, 'reason' => $exception->getMessage()]);
            }
        }

        return $summary;
    }

    private function notify(string $stage, ConsignmentStockLotPosition $lot, int $days, bool $autoInvoiced): void
    {
        try {
            $tenant = $this->tenantContext->getTenant() ?? Tenant::query()->find($lot->tenant_id);
            $recipients = $tenant?->users()->wherePivotIn('role', self::ROLES)->get();

            if ($recipients === null || $recipients->isEmpty()) {
                return;
            }

            $agreement = $lot->agreement;
            $partner = Contact::query()->find($agreement?->partner_id);
            $product = Product::query()->find($lot->product_id);

            Notification::send($recipients, new ConsignmentDeadlineNotification(
                stage: $stage,
                lotId: (string) $lot->id,
                agreementId: (string) $lot->agreement_id,
                agreementNumber: (string) $agreement?->agreement_number,
                partnerName: (string) ($partner?->company_name ?: trim((string) $partner?->first_name.' '.(string) $partner?->last_name)),
                productName: (string) $product?->name,
                ddtNumber: $lot->source_ddt_number,
                deadlineDate: $lot->statutory_1year_deadline_date->toDateString(),
                daysRemaining: $days,
                openQuantity: $lot->remaining_open_qty_at_partner,
                autoInvoiced: $autoInvoiced,
            ));
        } catch (Throwable $exception) {
            Log::warning('Consignment deadline notification failed.', ['lot_id' => (string) $lot->id, 'reason' => $exception->getMessage()]);
        }
    }
}
