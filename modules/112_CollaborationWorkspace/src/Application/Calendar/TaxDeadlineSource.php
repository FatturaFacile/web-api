<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Calendar;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use InvalidArgumentException;
use Modules\CollaborationWorkspace\Application\Contracts\ErpCalendarEventSource;
use Modules\CollaborationWorkspace\Application\Dto\ErpCalendarItem;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Domain\Enums\ErpEntityType;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventContent;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;
use Modules\TaxPaymentCompliance\Models\SwissTaxInstallment;

/**
 * The fiscal deadlines of the company (Mod 109): the due dates of the open F24 payment forms and of the Swiss provisional tax installments, as all day events.
 * Only users who may read the tax payment module of the company receive them.
 */
final class TaxDeadlineSource implements ErpCalendarEventSource
{
    public function __construct(
        private readonly CollaborationDictionary $dictionary,
        private readonly ModuleAccessGate $gate,
        private readonly TenantContext $tenants,
    ) {}

    public function type(): ErpEntityType
    {
        return ErpEntityType::TaxDeadline;
    }

    public function items(User $user, CarbonImmutable $from, CarbonImmutable $to, string $locale): array
    {
        try {
            if (! $this->gate->allows($user, $this->tenants->getTenantId(), 'tax_payments', 'read')) {
                return [];
            }
        } catch (InvalidArgumentException) {
            return [];
        }

        $f24 = $this->dictionary->text($locale, 'COLLAB_WS.CALENDAR.DEADLINE.F24');
        $swiss = $this->dictionary->text($locale, 'COLLAB_WS.CALENDAR.DEADLINE.SWISS_INSTALLMENT');
        $prefix = $this->dictionary->text($locale, 'COLLAB_WS.CALENDAR.PREFIX.TAX_DEADLINE');
        $items = [];

        $forms = ItalianF24TaxDelegation::query()->select(['id', 'payment_due_date'])->whereNotNull('payment_due_date')
            ->where('status', '!=', 'paid_reconciled')
            ->whereBetween('payment_due_date', [$from->toDateString(), $to->toDateString()])->get();

        foreach ($forms as $form) {
            $items[] = new ErpCalendarItem((string) $form->id, $this->allDay($prefix.': '.$f24, CarbonImmutable::parse($form->payment_due_date->toDateString(), 'UTC')));
        }

        $installments = SwissTaxInstallment::query()->select(['id', 'due_date'])->whereNotNull('due_date')
            ->whereNotIn('status', ['paid'])
            ->whereBetween('due_date', [$from->toDateString(), $to->toDateString()])->get();

        foreach ($installments as $installment) {
            $items[] = new ErpCalendarItem((string) $installment->id, $this->allDay($prefix.': '.$swiss, CarbonImmutable::parse($installment->due_date->toDateString(), 'UTC')));
        }

        return $items;
    }

    public function applyExternalChange(string $entityId, User $user, CalendarEventContent $content): bool
    {
        // A statutory due date is not editable from a calendar.
        return false;
    }

    private function allDay(string $summary, CarbonImmutable $day): CalendarEventContent
    {
        return new CalendarEventContent($summary, '', $day->startOfDay(), $day->startOfDay()->addDay(), true, null, 'free');
    }
}
