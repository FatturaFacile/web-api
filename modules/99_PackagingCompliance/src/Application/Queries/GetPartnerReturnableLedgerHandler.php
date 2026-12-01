<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Queries;

use App\Models\Contact;
use Illuminate\Support\Collection;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Application\Services\ReturnableLedgerService;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

final class GetPartnerReturnableLedgerHandler
{
    public function __construct(private readonly ReturnableLedgerService $ledger) {}

    /**
     * @return array{partner: array{id: string, name: string, country: string|null}, balances: list<array<string, mixed>>, entries: Collection<int, ReturnablePackagingLedgerEntry>, totals: array{deposit_held: float, overdue_qty: float}}
     */
    public function handle(GetPartnerReturnableLedgerQuery $query): array
    {
        $partner = Contact::query()->find($query->partnerId) ?? throw PackagingComplianceException::because('contact_not_found', [], 404);
        $balances = $this->ledger->balances(['partner_id' => $query->partnerId], $query->referenceDate);

        $entries = ReturnablePackagingLedgerEntry::query()
            ->where('partner_id', $query->partnerId)
            ->with(['partner', 'containerTypeModel'])
            ->orderByDesc('document_date')
            ->orderByDesc('created_at')
            ->get();

        $held = '0';
        $overdue = '0';

        foreach ($balances as $balance) {
            $held = Dec::add($held, (string) $balance['deposit_held']);
            $overdue = Dec::add($overdue, (string) $balance['overdue_qty']);
        }

        return [
            'partner' => ['id' => (string) $partner->id, 'name' => $this->ledger->partnerName($partner), 'country' => $partner->country],
            'balances' => $balances,
            'entries' => $entries,
            'totals' => ['deposit_held' => (float) $held, 'overdue_qty' => (float) $overdue],
        ];
    }
}
