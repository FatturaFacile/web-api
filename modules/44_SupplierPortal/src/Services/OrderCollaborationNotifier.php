<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Models\Contact;
use App\Models\User;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\Asn;
use Modules\SupplierPortal\Models\OrderChangeProposal;
use Modules\SupplierPortal\Notifications\AsnSubmittedNotification;
use Modules\SupplierPortal\Notifications\OrderChangeDecidedNotification;
use Modules\SupplierPortal\Notifications\OrderChangeProposedNotification;

/**
 * Who hears about what in the order collaboration. The buyer (the user who created the order, else the purchasing staff)
 * gets a database notification and a mail in their own language when a supplier proposes a change or announces a
 * shipment; the supplier gets a mail in the document language of its contact when a proposal is decided.
 */
final readonly class OrderCollaborationNotifier
{
    /**
     * Roles notified when the order has no creator to address.
     *
     * @var list<string>
     */
    public const array BuyerRoles = ['owner', 'admin', 'purchasing', 'procurement_manager'];

    /**
     * Roles notified in addition to the buyer when a shipment is announced.
     *
     * @var list<string>
     */
    public const array WarehouseRoles = ['warehouse'];

    public const array Locales = ['it', 'en', 'de', 'fr'];

    public function proposalSubmitted(OrderChangeProposal $proposal, PurchaseOrder $order, Supplier $supplier): void
    {
        $notification = fn (): OrderChangeProposedNotification => new OrderChangeProposedNotification(
            (string) $proposal->id,
            (string) $order->id,
            (string) $order->order_number,
            (string) $supplier->company_name,
            $proposal->lines()->count(),
        );

        foreach ($this->buyers($order) as $user) {
            Notification::send($user, $notification()->locale($this->localeOf($user->locale)));
        }
    }

    public function proposalDecided(OrderChangeProposal $proposal, PurchaseOrder $order, Supplier $supplier, bool $approved, ?string $reason): void
    {
        $contact = $this->contactOf($supplier);
        $email = (string) data_get($contact, 'email', '');

        if ($email === '') {
            return;
        }

        Notification::route('mail', $email)->notify(
            (new OrderChangeDecidedNotification((string) $proposal->id, (string) $order->order_number, $approved, $reason))
                ->locale($this->localeOf($contact?->document_language)),
        );
    }

    public function asnSubmitted(Asn $asn, PurchaseOrder $order, Supplier $supplier): void
    {
        $recipients = $this->buyers($order)->merge($this->usersWithRoles((string) $order->tenant_id, self::WarehouseRoles))->unique('id');

        foreach ($recipients as $user) {
            Notification::send($user, (new AsnSubmittedNotification(
                (string) $asn->id,
                (string) $asn->asn_number,
                (string) $order->order_number,
                (string) $supplier->company_name,
                (string) $asn->supplier_ddt_number,
                $asn->expected_arrival_date?->toDateString(),
            ))->locale($this->localeOf($user->locale)));
        }
    }

    /**
     * @return Collection<int, User>
     */
    private function buyers(PurchaseOrder $order): Collection
    {
        $tenantId = (string) $order->tenant_id;

        if ($order->created_by !== null) {
            $creator = User::query()
                ->whereKey((string) $order->created_by)
                ->whereIn('id', DB::table('tenant_user')->where('tenant_id', $tenantId)->pluck('user_id')->all())
                ->get();

            if ($creator->isNotEmpty()) {
                return $creator;
            }
        }

        return $this->usersWithRoles($tenantId, self::BuyerRoles);
    }

    /**
     * @param  list<string>  $roles
     * @return Collection<int, User>
     */
    private function usersWithRoles(string $tenantId, array $roles): Collection
    {
        $ids = DB::table('tenant_user')->where('tenant_id', $tenantId)->whereIn('role', $roles)->pluck('user_id')->all();

        return User::query()->whereIn('id', $ids)->get();
    }

    private function contactOf(Supplier $supplier): ?Contact
    {
        return Contact::query()->whereKey((string) ($supplier->contact_id ?? $supplier->id))->first() ?? Contact::query()->whereKey((string) $supplier->id)->first();
    }

    /**
     * One of the four supported languages ("it-CH" gives "it"); Italian when unknown.
     */
    private function localeOf(?string $locale): string
    {
        $language = strtolower(substr((string) $locale, 0, 2));

        return in_array($language, self::Locales, true) ? $language : 'it';
    }
}
