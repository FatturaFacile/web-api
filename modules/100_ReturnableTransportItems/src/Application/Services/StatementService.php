<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use App\Contracts\PdfGenerator;
use App\Models\Contact;
use Carbon\CarbonInterface;
use Illuminate\Support\Facades\Notification;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Domain\Services\DemurrageMath;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiMovementAllocation;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;
use Modules\ReturnableTransportItems\Notifications\RtiCustodyStatementNotification;

/**
 * Custody statement of a customer, supplier or carrier: every item still at the counterparty with its free period (days left or days overdue), the FIFO aging
 * of the quantity and the demurrage accrued. It is served as JSON (screen, customer portal), as a PDF and by e-mail with a link to the portal.
 */
final class StatementService
{
    /** Aging buckets by days beyond the free period: label => [from, to]. */
    private const array BUCKETS = ['within_free' => [null, 0], 'overdue_1_30' => [1, 30], 'overdue_31_60' => [31, 60], 'overdue_61_90' => [61, 90], 'overdue_over_90' => [91, null]];

    public function __construct(
        private readonly DemurrageMath $math,
        private readonly RtiDictionary $dictionary,
        private readonly PdfGenerator $pdf,
        private readonly PortalService $portal,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function statement(CounterpartyType $counterpartyType, string $counterpartyId, ?CarbonInterface $asOf = null): array
    {
        $asOf ??= now();
        $types = RtiContainerType::query()->get()->keyBy(fn (RtiContainerType $type): string => (string) $type->getKey());
        $movements = RtiCustodyMovement::query()
            ->where('counterparty_type', $counterpartyType->value)
            ->where('counterparty_id', $counterpartyId)
            ->whereIn('movement_type', CustodyBalanceProjector::openingTypes())
            ->where('is_fully_closed', false)
            ->where('remaining_open_quantity', '>', 0)
            ->where('movement_date', '<=', $asOf)
            ->orderBy('movement_date')
            ->orderBy('movement_number')
            ->get();
        $serials = RtiSerializedUnit::query()->whereIn('id', $movements->pluck('rti_serialized_unit_id')->filter()->all())->pluck('serial_number', 'id');

        $lines = [];
        $summary = [];
        $aging = array_fill_keys(array_keys(self::BUCKETS), 0.0);
        $accruedTotals = [];

        foreach ($movements as $movement) {
            $type = $types[$movement->rti_container_type_id];
            $held = $this->math->daysHeld($movement->movement_date, $asOf);
            $overdueDays = $this->math->overdueDays($held, $movement->free_days_applied, $movement->grace_days_applied);
            $accrued = $this->math->amount($movement->remaining_open_quantity, $this->math->billableDays($held, $movement->free_days_applied, $movement->grace_days_applied, $movement->demurrage_billed_days), $movement->daily_demurrage_rate_applied);
            $lines[] = [
                'movement_id' => (string) $movement->getKey(),
                'movement_number' => $movement->movement_number,
                'container_type_id' => (string) $type->getKey(),
                'container_type_code' => $type->code,
                'container_type_name' => $type->name,
                'serial_number' => $serials[$movement->rti_serialized_unit_id] ?? null,
                'quantity' => $movement->remaining_open_quantity,
                'since' => $movement->movement_date->toDateString(),
                'free_days' => $movement->free_days_applied + $movement->grace_days_applied,
                'free_until' => $movement->free_until_date?->toDateString(),
                'days_held' => $held,
                'days_remaining' => $this->math->freeDaysRemaining($movement->movement_date, $movement->free_days_applied, $asOf, $movement->grace_days_applied),
                'overdue_days' => $overdueDays,
                'is_overdue' => $overdueDays > 0,
                'daily_rate' => $movement->daily_demurrage_rate_applied,
                'accrued' => $accrued,
                'currency' => $movement->currency,
            ];

            $typeKey = (string) $type->getKey();
            $summary[$typeKey] ??= ['container_type_id' => $typeKey, 'container_type_code' => $type->code, 'container_type_name' => $type->name, 'quantity' => 0.0, 'serialized_units' => 0, 'overdue_quantity' => 0.0, 'accrued' => 0.0, 'currency' => $movement->currency];
            $summary[$typeKey]['quantity'] += $movement->remaining_open_quantity;
            $summary[$typeKey]['serialized_units'] += $movement->rti_serialized_unit_id !== null ? 1 : 0;
            $summary[$typeKey]['overdue_quantity'] += $overdueDays > 0 ? $movement->remaining_open_quantity : 0.0;
            $summary[$typeKey]['accrued'] = round($summary[$typeKey]['accrued'] + $accrued, 2);
            $aging[$this->bucket($overdueDays)] += $movement->remaining_open_quantity;
            $accruedTotals[$movement->currency] = round(($accruedTotals[$movement->currency] ?? 0.0) + $accrued, 2);
        }

        foreach (RtiMovementAllocation::query()->whereNull('billing_id')->with('outbound')->whereIn('outbound_movement_id', RtiCustodyMovement::query()->where('counterparty_type', $counterpartyType->value)->where('counterparty_id', $counterpartyId)->select('id'))->get() as $allocation) {
            $outbound = $allocation->outbound;
            $accrued = $this->math->amount($allocation->quantity, $this->math->billableDays($allocation->days_held, $outbound->free_days_applied, $outbound->grace_days_applied, $allocation->already_billed_days), $outbound->daily_demurrage_rate_applied);
            $accruedTotals[$outbound->currency] = round(($accruedTotals[$outbound->currency] ?? 0.0) + $accrued, 2);
        }

        $contact = Contact::query()->find($counterpartyId);

        return [
            'counterparty' => ['type' => $counterpartyType->value, 'id' => $counterpartyId, 'name' => $this->name($contact), 'email' => $contact?->email],
            'as_of' => $asOf->toDateString(),
            'lines' => $lines,
            'summary' => array_values($summary),
            'aging' => array_map(static fn (float $quantity): float => round($quantity, 3), $aging),
            'totals' => [
                'quantity' => round(array_sum(array_column($lines, 'quantity')), 3),
                'overdue_quantity' => round(array_sum(array_map(static fn (array $line): float => $line['is_overdue'] ? $line['quantity'] : 0.0, $lines)), 3),
                'accrued' => $accruedTotals,
            ],
        ];
    }

    /**
     * Statement as a PDF in the language of the request.
     *
     * @return array{content: string, filename: string, mime: string}
     */
    public function pdf(CounterpartyType $counterpartyType, string $counterpartyId, ?string $locale, ?CarbonInterface $asOf = null): array
    {
        $statement = $this->statement($counterpartyType, $counterpartyId, $asOf);

        return [
            'content' => $this->pdf->render('rti::statement', ['statement' => $statement, 'phrases' => $this->dictionary->phrases($locale, 'RTI.STATEMENT.'), 'language' => $this->dictionary->language($locale)]),
            'filename' => 'rti-statement-'.$statement['as_of'].'.pdf',
            'mime' => 'application/pdf',
        ];
    }

    /**
     * E-mails the statement (PDF attached, link to the self-service portal) to the e-mail of the counterparty and remembers the dispatch on its balances.
     *
     * @return array{sent: bool, email: ?string, portal_url: string}
     */
    public function send(CounterpartyType $counterpartyType, string $counterpartyId, ?string $locale = null): array
    {
        $contact = Contact::query()->find($counterpartyId);
        $email = trim((string) $contact?->email);

        if ($email === '') {
            throw RtiRuleViolation::because('COUNTERPARTY_HAS_NO_EMAIL', ['counterparty_id' => $counterpartyId]);
        }

        $link = $this->portal->createLink($counterpartyType, $counterpartyId);
        $file = $this->pdf($counterpartyType, $counterpartyId, $locale);

        Notification::route('mail', $email)->notify(new RtiCustodyStatementNotification(
            language: $this->dictionary->language($locale),
            counterpartyName: $this->name($contact),
            portalUrl: $link['url'],
            expiresAt: $link['expires_at'],
            pdf: $file['content'],
            filename: $file['filename'],
            phrases: $this->dictionary->phrases($locale, 'RTI.STATEMENT.'),
        ));

        RtiCustodyBalance::query()->where('counterparty_type', $counterpartyType->value)->where('counterparty_id', $counterpartyId)->update(['last_statement_sent_at' => now()]);

        return ['sent' => true, 'email' => $email, 'portal_url' => $link['url']];
    }

    /**
     * Counterparties that hold returnable items, optionally only those with overdue items.
     *
     * @return list<array{type: CounterpartyType, id: string}>
     */
    public function holders(bool $onlyOverdue = false): array
    {
        $query = RtiCustodyBalance::query()->where('quantity_in_custody', '>', 0);

        if ($onlyOverdue) {
            $query->where('overdue_quantity', '>', 0);
        }

        return $query->get()->unique(fn (RtiCustodyBalance $balance): string => $balance->counterparty_type->value.'|'.$balance->counterparty_id)
            ->map(static fn (RtiCustodyBalance $balance): array => ['type' => $balance->counterparty_type, 'id' => $balance->counterparty_id])
            ->values()
            ->all();
    }

    private function bucket(int $overdueDays): string
    {
        foreach (self::BUCKETS as $label => [$from, $to]) {
            if (($from === null || $overdueDays >= $from) && ($to === null || $overdueDays <= $to)) {
                return $label;
            }
        }

        return 'overdue_over_90';
    }

    private function name(?Contact $contact): string
    {
        if ($contact === null) {
            return '';
        }

        return (string) ($contact->company_name ?: trim((string) $contact->first_name.' '.(string) $contact->last_name));
    }
}
