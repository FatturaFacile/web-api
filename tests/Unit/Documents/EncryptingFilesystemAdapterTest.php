<?php

declare(strict_types=1);

use League\Flysystem\Config;
use League\Flysystem\Local\LocalFilesystemAdapter;
use League\Flysystem\UnableToReadFile;
use Modules\Documents\Vault\EncryptingFilesystemAdapter;

function vaultInner(): LocalFilesystemAdapter
{
    $directory = sys_get_temp_dir().DIRECTORY_SEPARATOR.'dms-vault-test-'.bin2hex(random_bytes(6));
    mkdir($directory, 0700, true);
    $GLOBALS['dms_vault_test_dirs'][] = $directory;

    return new LocalFilesystemAdapter($directory);
}

function vaultAdapter(?LocalFilesystemAdapter &$inner = null, string $key = 'master-key-of-the-tests-0123456789'): EncryptingFilesystemAdapter
{
    $inner ??= vaultInner();

    return new EncryptingFilesystemAdapter($inner, hash('sha256', $key, true));
}

test('a file is encrypted at rest and decrypted on read', function (): void {
    $inner = vaultInner();
    $vault = vaultAdapter($inner);

    $vault->write('tenants/a/dms/contract.txt', 'confidential clauses', new Config);

    $raw = $inner->read('tenants/a/dms/contract.txt');

    expect(str_starts_with($raw, 'FFV1'))->toBeTrue()
        ->and($raw)->not->toContain('confidential')
        ->and($vault->read('tenants/a/dms/contract.txt'))->toBe('confidential clauses');
});

test('every file gets its own data key and nonce', function (): void {
    $inner = vaultInner();
    $vault = vaultAdapter($inner);

    $vault->write('tenants/a/dms/one.txt', 'same bytes', new Config);
    $vault->write('tenants/a/dms/two.txt', 'same bytes', new Config);

    expect($inner->read('tenants/a/dms/one.txt'))->not->toBe($inner->read('tenants/a/dms/two.txt'));
});

test('the key of a tenant cannot open the file of another tenant', function (): void {
    $inner = vaultInner();
    $vault = vaultAdapter($inner);
    $vault->write('tenants/a/dms/secret.txt', 'tenant a only', new Config);

    // The same bytes moved under the folder of another tenant are opened with that tenant's key and fail.
    $inner->write('tenants/b/dms/secret.txt', $inner->read('tenants/a/dms/secret.txt'), new Config);

    expect(fn () => $vault->read('tenants/b/dms/secret.txt'))->toThrow(UnableToReadFile::class);
});

test('a wrong master key and tampered content are both refused', function (): void {
    $inner = vaultInner();
    $vault = vaultAdapter($inner);
    $vault->write('tenants/a/dms/file.txt', 'payload', new Config);

    $other = new EncryptingFilesystemAdapter($inner, hash('sha256', 'another key', true));
    expect(fn () => $other->read('tenants/a/dms/file.txt'))->toThrow(UnableToReadFile::class);

    $raw = $inner->read('tenants/a/dms/file.txt');
    $inner->write('tenants/a/dms/file.txt', substr($raw, 0, -1).chr(ord(substr($raw, -1)) ^ 1), new Config);
    expect(fn () => $vault->read('tenants/a/dms/file.txt'))->toThrow(UnableToReadFile::class);
});

test('files written before the vault existed are returned as they are', function (): void {
    $inner = vaultInner();
    $vault = vaultAdapter($inner);
    $inner->write('tenants/a/dms/legacy.txt', 'plain legacy file', new Config);

    expect($vault->read('tenants/a/dms/legacy.txt'))->toBe('plain legacy file')
        ->and($vault->fileSize('tenants/a/dms/legacy.txt')->fileSize())->toBe(17);
});

test('the size announced is the size of the plain text', function (): void {
    $inner = vaultInner();
    $vault = vaultAdapter($inner);
    $vault->write('tenants/a/dms/size.txt', str_repeat('x', 1000), new Config);

    expect($vault->fileSize('tenants/a/dms/size.txt')->fileSize())->toBe(1000)
        ->and($inner->fileSize('tenants/a/dms/size.txt')->fileSize())->toBe(1000 + EncryptingFilesystemAdapter::Overhead);
});

test('streams are encrypted and the mime type is detected on the plain text', function (): void {
    $inner = vaultInner();
    $vault = vaultAdapter($inner);
    $stream = fopen('php://temp', 'r+b');
    fwrite($stream, "%PDF-1.4\nfake pdf body");
    rewind($stream);

    $vault->writeStream('tenants/a/dms/doc.pdf', $stream, new Config);

    expect(stream_get_contents($vault->readStream('tenants/a/dms/doc.pdf')))->toBe("%PDF-1.4\nfake pdf body")
        ->and($vault->mimeType('tenants/a/dms/doc.pdf')->mimeType())->toBe('application/pdf');
});

afterEach(function (): void {
    foreach ($GLOBALS['dms_vault_test_dirs'] ?? [] as $directory) {
        foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator($directory, FilesystemIterator::SKIP_DOTS), RecursiveIteratorIterator::CHILD_FIRST) as $entry) {
            $entry->isDir() ? @rmdir($entry->getPathname()) : @unlink($entry->getPathname());
        }
        @rmdir($directory);
    }

    $GLOBALS['dms_vault_test_dirs'] = [];
});
