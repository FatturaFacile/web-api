<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Http;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Models\SignatureTrustAnchor;
use Modules\ElectronicSignature\Models\SignatureTrustListSync;
use Modules\ElectronicSignature\Services\PlatformSealService;
use Modules\ElectronicSignature\Services\Validation\TrustListService;

uses(RefreshDatabase::class);

/**
 * A trusted list in the ETSI TS 119 612 layout with one service per entry of `$services`.
 *
 * @param  list<array{type: string, status: string, name: string, certificate: string}>  $services
 */
function trustListXml(string $territory, array $services): string
{
    $entries = '';

    foreach ($services as $service) {
        $der = trim((string) preg_replace('/-----[A-Z ]+-----|\s+/', '', $service['certificate']));
        $entries .= '<TSPService><ServiceInformation>'
            .'<ServiceTypeIdentifier>'.$service['type'].'</ServiceTypeIdentifier>'
            .'<ServiceName><Name xml:lang="en">'.$service['name'].'</Name></ServiceName>'
            .'<ServiceDigitalIdentity><DigitalId><X509Certificate>'.$der.'</X509Certificate></DigitalId></ServiceDigitalIdentity>'
            .'<ServiceStatus>'.$service['status'].'</ServiceStatus>'
            .'</ServiceInformation></TSPService>';
    }

    return '<?xml version="1.0" encoding="UTF-8"?><TrustServiceStatusList xmlns="http://uri.etsi.org/02231/v2#">'
        .'<SchemeInformation><SchemeTerritory>'.$territory.'</SchemeTerritory></SchemeInformation>'
        .'<TrustServiceProviderList><TrustServiceProvider><TSPServices>'.$entries.'</TSPServices></TrustServiceProvider></TrustServiceProviderList>'
        .'</TrustServiceStatusList>';
}

beforeEach(function (): void {
    config([
        'electronic_signature.trust_lists.zertes_tsl.url' => 'https://tsl.example.test/ch-tsl.xml',
        'electronic_signature.trust_lists.eu_lotl.url' => 'https://lotl.example.test/eu-lotl.xml',
        'electronic_signature.trust_lists.eu_lotl.max_member_lists' => 5,
    ]);
});

it('stores the active trust services of a trusted list and tells the qualified ones apart', function (): void {
    $seal = app(PlatformSealService::class);
    $qualified = $seal->generate('Qualified CA');
    $plain = $seal->generate('Plain CA');
    $withdrawn = $seal->generate('Withdrawn CA');

    Http::fake(['tsl.example.test/*' => Http::response(trustListXml('CH', [
        ['type' => 'http://uri.etsi.org/TrstSvc/Svctype/CA/QC', 'status' => 'http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted', 'name' => 'Qualified CA', 'certificate' => $qualified['certificate']],
        ['type' => 'http://uri.etsi.org/TrstSvc/Svctype/CA/PKC', 'status' => 'http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted', 'name' => 'Plain CA', 'certificate' => $plain['certificate']],
        ['type' => 'http://uri.etsi.org/TrstSvc/Svctype/CA/QC', 'status' => 'http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/withdrawn', 'name' => 'Withdrawn CA', 'certificate' => $withdrawn['certificate']],
    ]))]);

    $run = app(TrustListService::class)->sync(SignatureTrustAnchor::ZertesTsl);

    expect($run->status)->toBe('ok')
        ->and($run->anchors_count)->toBe(2)
        ->and(SignatureTrustAnchor::query()->where('source', 'zertes_tsl')->count())->toBe(2)
        ->and(SignatureTrustAnchor::query()->where('service_name', 'Qualified CA')->firstOrFail()->qualified)->toBeTrue()
        ->and(SignatureTrustAnchor::query()->where('service_name', 'Plain CA')->firstOrFail()->qualified)->toBeFalse()
        ->and(SignatureTrustAnchor::query()->where('service_name', 'Withdrawn CA')->exists())->toBeFalse()
        ->and(SignatureTrustAnchor::query()->first()->country)->toBe('CH');
});

it('follows the member state lists of the EU list of lists', function (): void {
    $member = app(PlatformSealService::class)->generate('Italian QTSP');
    $lotl = '<?xml version="1.0"?><TrustServiceStatusList xmlns="http://uri.etsi.org/02231/v2#"><SchemeInformation><PointersToOtherTSL>'
        .'<OtherTSLPointer><TSLLocation>https://it.example.test/tsl.xml</TSLLocation><AdditionalInformation><OtherInformation><SchemeTerritory>IT</SchemeTerritory></OtherInformation><OtherInformation><MimeType>application/vnd.etsi.tsl+xml</MimeType></OtherInformation></AdditionalInformation></OtherTSLPointer>'
        .'<OtherTSLPointer><TSLLocation>https://pdf.example.test/tsl.pdf</TSLLocation><AdditionalInformation><OtherInformation><MimeType>application/pdf</MimeType></OtherInformation></AdditionalInformation></OtherTSLPointer>'
        .'</PointersToOtherTSL></SchemeInformation></TrustServiceStatusList>';

    Http::fake([
        'lotl.example.test/*' => Http::response($lotl),
        'it.example.test/*' => Http::response(trustListXml('IT', [['type' => 'http://uri.etsi.org/TrstSvc/Svctype/CA/QC', 'status' => 'http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted', 'name' => 'Italian QTSP', 'certificate' => $member['certificate']]])),
    ]);

    $run = app(TrustListService::class)->sync(SignatureTrustAnchor::EuLotl);

    expect($run->status)->toBe('ok')
        ->and($run->anchors_count)->toBe(1)
        ->and(SignatureTrustAnchor::query()->firstOrFail()->country)->toBe('IT');

    Http::assertNotSent(static fn ($request): bool => str_contains($request->url(), 'pdf.example.test'));
});

it('keeps the previous anchors when a later synchronisation fails and removes the ones that left the list', function (): void {
    $seal = app(PlatformSealService::class);
    $kept = $seal->generate('Kept CA');
    $dropped = $seal->generate('Dropped CA');
    $service = app(TrustListService::class);
    $type = 'http://uri.etsi.org/TrstSvc/Svctype/CA/QC';
    $status = 'http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted';

    Http::fake(['tsl.example.test/*' => Http::response(trustListXml('CH', [
        ['type' => $type, 'status' => $status, 'name' => 'Kept CA', 'certificate' => $kept['certificate']],
        ['type' => $type, 'status' => $status, 'name' => 'Dropped CA', 'certificate' => $dropped['certificate']],
    ]))]);
    $service->sync(SignatureTrustAnchor::ZertesTsl);

    Http::fake(['tsl.example.test/*' => Http::response('', 503)]);
    $failed = $service->sync(SignatureTrustAnchor::ZertesTsl);

    expect($failed->status)->toBe('failed')
        ->and($failed->error)->toBe('trust_list_unreachable')
        ->and(SignatureTrustAnchor::query()->count())->toBe(2);

    $later = now()->addMinute();
    $this->travelTo($later);
    Http::fake(['tsl.example.test/*' => Http::response(trustListXml('CH', [['type' => $type, 'status' => $status, 'name' => 'Kept CA', 'certificate' => $kept['certificate']]]))]);
    $service->sync(SignatureTrustAnchor::ZertesTsl);

    expect(SignatureTrustAnchor::query()->pluck('service_name')->all())->toBe(['Kept CA'])
        ->and(SignatureTrustListSync::query()->where('status', 'ok')->count())->toBe(2);
});

it('records a document that is not XML as a failed run', function (): void {
    Http::fake(['tsl.example.test/*' => Http::response('<html>not a trusted list')]);

    $run = app(TrustListService::class)->sync(SignatureTrustAnchor::ZertesTsl);

    expect($run->status)->toBe('failed')->and($run->error)->toBe('trust_list_invalid');
});

it('refuses a source it does not know and one that has no address', function (): void {
    config(['electronic_signature.trust_lists.zertes_tsl.url' => null]);

    expect(fn () => app(TrustListService::class)->sync('somewhere_else'))->toThrow(SignatureException::class)
        ->and(fn () => app(TrustListService::class)->sync(SignatureTrustAnchor::ZertesTsl))->toThrow(SignatureException::class);
});

it('reports how many anchors each source holds and when it was last refreshed', function (): void {
    $member = app(PlatformSealService::class)->generate('Swiss CA');
    Http::fake(['tsl.example.test/*' => Http::response(trustListXml('CH', [['type' => 'http://uri.etsi.org/TrstSvc/Svctype/CA/QC', 'status' => 'http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted', 'name' => 'Swiss CA', 'certificate' => $member['certificate']]]))]);
    $service = app(TrustListService::class);

    expect($service->hasAnchors())->toBeFalse()
        ->and($service->status())->toBe([
            ['source' => 'eu_lotl', 'anchors_count' => 0, 'synced_at' => null],
            ['source' => 'zertes_tsl', 'anchors_count' => 0, 'synced_at' => null],
        ]);

    $service->sync(SignatureTrustAnchor::ZertesTsl);
    $status = $service->status();

    expect($service->hasAnchors())->toBeTrue()
        ->and($status[1]['anchors_count'])->toBe(1)
        ->and($status[1]['synced_at'])->not->toBeNull()
        ->and($status[0]['anchors_count'])->toBe(0);
});

it('matches a chain to the anchor that is listed or that issued one of its certificates', function (): void {
    $anchorKey = app(PlatformSealService::class)->generate('Listed CA');
    $other = app(PlatformSealService::class)->generate('Not listed');
    $type = 'http://uri.etsi.org/TrstSvc/Svctype/CA/QC';
    Http::fake(['tsl.example.test/*' => Http::response(trustListXml('CH', [['type' => $type, 'status' => 'http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted', 'name' => 'Listed CA', 'certificate' => $anchorKey['certificate']]]))]);
    $service = app(TrustListService::class);
    $service->sync(SignatureTrustAnchor::ZertesTsl);

    expect($service->matches([$anchorKey['certificate']]))->toBe(['zertes_tsl' => ['qualified' => true, 'service_name' => 'Listed CA']])
        ->and($service->matches([$other['certificate']]))->toBe([])
        ->and($service->matches([]))->toBe([]);
});

it('runs from the console, one source or all, and skips a source that is not configured', function (): void {
    $member = app(PlatformSealService::class)->generate('Console CA');
    config(['electronic_signature.trust_lists.eu_lotl.url' => null]);
    Http::fake(['tsl.example.test/*' => Http::response(trustListXml('CH', [['type' => 'http://uri.etsi.org/TrstSvc/Svctype/CA/QC', 'status' => 'http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted', 'name' => 'Console CA', 'certificate' => $member['certificate']]]))]);

    $this->artisan('signatures:sync-trust-lists')->expectsOutputToContain('zertes_tsl: 1 trust anchors')->assertSuccessful();
    $this->artisan('signatures:sync-trust-lists', ['source' => 'eu_lotl'])->assertFailed();
});
