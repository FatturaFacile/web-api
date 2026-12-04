<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Exceptions\BusinessRuleException;
use App\Models\PortalAccessToken;
use App\Services\Portal\PortalTokenService;
use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Mail;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Rfq;
use Modules\Procurement\Models\RfqSupplier;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Mail\SupplierPortalAccessMail;
use Modules\SupplierPortal\Models\SupplierMagicLink;

/**
 * Scoped magic links of the supplier portal. A buyer sends one for a login, a request for quotation or a purchase order;
 * it is valid for a limited time and works exactly once: opening it is exchanged for a session of a few hours (the
 * personal token of the portal) and lands on the record the link was sent for.
 */
final class SupplierMagicLinkService
{
    public const string LinkTokenType = 'supplier_portal_link';

    public function __construct(
        private readonly PortalTokenService $tokens,
        private readonly SupplierPortalAccessService $access,
        private readonly SupplierActivityLogger $activity,
        private readonly SupplierPortalLedger $ledger,
    ) {}

    /**
     * Creates the link and mails it. Earlier unused links for the same supplier, purpose and subject are revoked, so only
     * the newest one works.
     *
     * @throws BusinessRuleException when there is no address, or the subject is not the supplier's
     */
    public function issue(Supplier $supplier, string $purpose, ?string $subjectId, ?string $email, ?string $createdBy): SupplierMagicLink
    {
        $subjectType = $this->assertSubject($supplier, $purpose, $subjectId);
        $contact = $this->access->contactOf($supplier);
        $recipient = $email ?? $contact->email;

        if ((string) $recipient === '') {
            throw new BusinessRuleException('There is no email address to send the portal link to.');
        }

        $minutes = (int) config('supplier_portal.magic_link_minutes');

        $issued = DB::transaction(function () use ($supplier, $purpose, $subjectType, $subjectId, $contact, $recipient, $createdBy, $minutes): array {
            $stale = SupplierMagicLink::query()
                ->where('supplier_id', $supplier->id)
                ->where('purpose', $purpose)
                ->when($subjectId !== null, static fn ($query) => $query->where('subject_id', $subjectId))
                ->whereNull('redeemed_at')
                ->whereNull('revoked_at')
                ->get();

            foreach ($stale as $link) {
                $this->revoke($link);
            }

            $token = $this->tokens->createToken($contact, self::LinkTokenType, $supplier, CarbonImmutable::now()->addMinutes($minutes), isSingleUse: true);

            $link = SupplierMagicLink::query()->create([
                'tenant_id' => $supplier->tenant_id,
                'supplier_id' => $supplier->id,
                'portal_access_token_id' => $token['model']->id,
                'purpose' => $purpose,
                'subject_type' => $subjectType,
                'subject_id' => $subjectId,
                'sent_to' => (string) $recipient,
                'created_by' => $createdBy,
                'expires_at' => $token['model']->expires_at,
            ]);

            return ['link' => $link, 'token' => $token['token']];
        });

        $query = array_filter(['magic' => $issued['token'], 'purpose' => $purpose, 'subject' => $subjectId]);
        Mail::to((string) $recipient)->locale($this->access->localeOf($supplier, $contact))->send(new SupplierPortalAccessMail(rtrim((string) config('supplier_portal.portal_url'), '/').'/magic?'.http_build_query($query), $issued['token']));

        $this->ledger->record('SUPPLIER_MAGIC_LINK_ISSUED', $issued['link'], ['supplier_id' => $supplier->id, 'purpose' => $purpose, 'subject_id' => $subjectId]);

        return $issued['link'];
    }

    /**
     * Exchanges a link for a session: the link is consumed, a session token is issued and the activity is logged.
     *
     * @return array{token: string, expires_at: string, purpose: string, subject_type: ?string, subject_id: ?string, supplier: array{id: string, company_name: string}}
     */
    public function redeem(string $plaintext, Request $request): array
    {
        $login = $this->tokens->resolveToken($plaintext, self::LinkTokenType);
        $supplier = Supplier::query()->where('tenant_id', $login->tenant_id)->findOrFail($login->scope_id);
        $link = SupplierMagicLink::query()->where('portal_access_token_id', $login->id)->first();

        if ($link === null || ! $link->isUsable()) {
            abort(410, 'This portal access link has expired or was already used.');
        }

        $session = DB::transaction(function () use ($login, $link, $supplier, $request): array {
            $login->markUsed();
            $link->update(['redeemed_at' => now(), 'redeemed_ip' => $request->ip()]);

            return $this->tokens->createToken($this->access->contactOf($supplier), SupplierPortalAccessService::TokenType, $supplier, CarbonImmutable::now()->addHours((int) config('supplier_portal.session_hours')));
        });

        $this->activity->supplierSession($request, $supplier, $session['model'], 'magic_link_redeemed', 'magic_link', (string) $link->id, ['purpose' => $link->purpose, 'subject_id' => $link->subject_id]);
        $this->activity->supplierSession($request, $supplier, $session['model'], 'login', 'supplier', (string) $supplier->id, ['method' => 'magic_link']);

        return [
            'token' => $session['token'],
            'expires_at' => $session['model']->expires_at->toIso8601String(),
            'purpose' => (string) $link->purpose,
            'subject_type' => $link->subject_type,
            'subject_id' => $link->subject_id,
            'supplier' => ['id' => (string) $supplier->id, 'company_name' => (string) $supplier->company_name],
        ];
    }

    /**
     * Ends a session (the portal access token of the request).
     */
    public function logout(PortalAccessToken $access, Request $request, Supplier $supplier): void
    {
        $access->update(['revoked_at' => now()]);
        $this->activity->supplierSession($request, $supplier, $access, 'logout', 'supplier', (string) $supplier->id);
    }

    /**
     * Withdraws a link that was not used yet.
     *
     * @throws BusinessRuleException
     */
    public function revoke(SupplierMagicLink $link): SupplierMagicLink
    {
        if ($link->redeemed_at !== null) {
            throw new BusinessRuleException('This link was already used.');
        }

        $link->update(['revoked_at' => now()]);

        if ($link->portal_access_token_id !== null) {
            PortalAccessToken::withoutGlobalScopes()->whereKey($link->portal_access_token_id)->update(['revoked_at' => now()]);
        }

        return $link;
    }

    /**
     * @throws BusinessRuleException
     */
    private function assertSubject(Supplier $supplier, string $purpose, ?string $subjectId): ?string
    {
        if ($purpose === SupplierMagicLink::PurposeLogin) {
            return null;
        }

        if ($subjectId === null) {
            throw new BusinessRuleException('A link for a request or an order needs the record it is sent for.');
        }

        if ($purpose === SupplierMagicLink::PurposeRfq) {
            $invited = Rfq::query()->whereKey($subjectId)->exists() && RfqSupplier::query()->where('rfq_id', $subjectId)->where('supplier_id', $supplier->id)->exists();

            return $invited ? 'rfq' : throw new BusinessRuleException('The supplier was not invited to this request for quotation.');
        }

        $owned = PurchaseOrder::query()->whereKey($subjectId)->where('supplier_id', $supplier->id)->exists();

        return $owned ? 'purchase_order' : throw new BusinessRuleException('This purchase order does not belong to the supplier.');
    }
}
