<?php

declare(strict_types=1);

use App\Services\Auth\Security\Cidr;
use App\Services\Auth\Security\CountryCodes;

test('addresses and networks of both IP versions are valid', function (): void {
    foreach (['203.0.113.7', '203.0.113.0/24', '0.0.0.0/0', '10.0.0.0/8', '2001:db8::1', '2001:db8::/32', '::/0', '::1/128'] as $cidr) {
        expect(Cidr::isValid($cidr))->toBeTrue($cidr);
    }
});

test('malformed networks are invalid', function (): void {
    foreach (['', 'abc', '203.0.113.0/33', '203.0.113.0/', '203.0.113.0/-1', '203.0.113.0/24/8', '2001:db8::/129', '300.1.1.1', '203.0.113.0/2x'] as $cidr) {
        expect(Cidr::isValid($cidr))->toBeFalse($cidr);
    }
});

test('an IPv4 network contains the addresses of its prefix only', function (): void {
    expect(Cidr::contains('203.0.113.0/24', '203.0.113.200'))->toBeTrue()
        ->and(Cidr::contains('203.0.113.0/24', '203.0.114.1'))->toBeFalse()
        ->and(Cidr::contains('10.0.0.0/8', '10.255.0.1'))->toBeTrue()
        ->and(Cidr::contains('192.168.1.64/26', '192.168.1.100'))->toBeTrue()
        ->and(Cidr::contains('192.168.1.64/26', '192.168.1.130'))->toBeFalse()
        ->and(Cidr::contains('0.0.0.0/0', '198.51.100.9'))->toBeTrue();
});

test('a bare address is a single host', function (): void {
    expect(Cidr::contains('203.0.113.7', '203.0.113.7'))->toBeTrue()
        ->and(Cidr::contains('203.0.113.7', '203.0.113.8'))->toBeFalse()
        ->and(Cidr::contains('2001:db8::1', '2001:db8::1'))->toBeTrue()
        ->and(Cidr::contains('2001:db8::1', '2001:db8::2'))->toBeFalse();
});

test('an IPv6 network contains the addresses of its prefix only', function (): void {
    expect(Cidr::contains('2001:db8::/32', '2001:db8:abcd::1'))->toBeTrue()
        ->and(Cidr::contains('2001:db8::/32', '2001:db9::1'))->toBeFalse()
        ->and(Cidr::contains('2001:db8:0:1::/64', '2001:db8:0:1:ffff::1'))->toBeTrue()
        ->and(Cidr::contains('2001:db8:0:1::/64', '2001:db8:0:2::1'))->toBeFalse();
});

test('the two IP versions never match each other, except an IPv4-mapped IPv6 address', function (): void {
    expect(Cidr::contains('203.0.113.0/24', '2001:db8::1'))->toBeFalse()
        ->and(Cidr::contains('2001:db8::/32', '203.0.113.7'))->toBeFalse()
        ->and(Cidr::contains('203.0.113.0/24', '::ffff:203.0.113.9'))->toBeTrue();
});

test('an invalid network or address never matches', function (): void {
    expect(Cidr::contains('nonsense', '203.0.113.7'))->toBeFalse()
        ->and(Cidr::contains('203.0.113.0/24', 'nonsense'))->toBeFalse();
});

test('the country list holds the ISO 3166-1 alpha-2 codes of the target markets', function (): void {
    expect(CountryCodes::ALL)->toContain('CH', 'IT', 'DE', 'FR', 'LI')
        ->and(CountryCodes::ALL)->not->toContain('ZZ', 'XX', 'UK')
        ->and(CountryCodes::ALL)->toHaveCount(249);
});
